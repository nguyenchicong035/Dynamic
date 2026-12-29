using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using B;
using C;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Share;
using CBoard.Windows.App.Views;
using CBoard.Windows.Core.Lan;
using CBoard.Windows.Core.Share;
using a;
using b;
using c;

namespace CBoard.Windows.App.Island;

internal sealed class PhonePanel : UserControl, IComponentConnector
{
	private enum Phase
	{
		Waiting,
		Offered,
		Receiving,
		Saved,
		Failed
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<global::b.i, bool> A;

		public static Action<global::b.i> A;

		internal bool A(global::b.i P_0)
		{
			return P_0.TickVisibility == Visibility.Visible;
		}

		internal void a(global::b.i P_0)
		{
			P_0.A(0L);
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public PhonePanel A;

		public LanFileOffer A;

		public Action A;

		internal void A()
		{
			this.A.Dispatcher.BeginInvoke((Action)delegate
			{
				this.A.m_A.Remove(this.A);
				if (this.A == this.A.m_A && this.A.m_A == Phase.Offered)
				{
					this.A.e();
				}
			});
		}

		internal void a()
		{
			this.A.m_A.Remove(this.A);
			if (this.A == this.A.m_A && this.A.m_A == Phase.Offered)
			{
				this.A.e();
			}
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public ScaleTransform A;

		public PhonePanel A;

		internal void A()
		{
			DoubleAnimation animation = Motion.Ambient(new DoubleAnimation(1.0, 3.0, TimeSpan.FromMilliseconds(1600L))
			{
				RepeatBehavior = RepeatBehavior.Forever,
				EasingFunction = new QuadraticEase
				{
					EasingMode = EasingMode.EaseOut
				}
			});
			this.A.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
			this.A.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
			this.A.A.BeginAnimation(UIElement.OpacityProperty, Motion.Ambient(new DoubleAnimation(1.0, 0.0, TimeSpan.FromMilliseconds(1600L))
			{
				RepeatBehavior = RepeatBehavior.Forever
			}));
		}

		internal void a()
		{
			this.A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			this.A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
			this.A.A.BeginAnimation(UIElement.OpacityProperty, null);
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public long A;

		internal global::b.i A(LanFile P_0)
		{
			global::b.i result = new global::b.i(P_0, this.A);
			this.A += P_0.Size;
			return result;
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public LanFileOffer A;

		public PhonePanel A;

		internal void A(double P_0)
		{
			D d = new D
			{
				A = (long)(P_0 * (double)this.A.TotalBytes)
			};
			this.A.m_A.ForEach(d.A);
			if (this.A == this.A.m_A)
			{
				this.A.d();
			}
		}

		internal void A(global::b.i P_0)
		{
			P_0.A(this.A.TotalBytes);
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public long A;

		internal void A(global::b.i P_0)
		{
			P_0.A(this.A);
		}
	}

	private readonly List<LanFileOffer> m_A = new List<LanFileOffer>();

	private Func<Task<Inbox>>? m_A;

	private Inbox? m_A;

	private bool m_A;

	private LanFileOffer? m_A;

	private global::A.S? m_A;

	private List<global::b.i> m_A = new List<global::b.i>();

	private Phase m_A;

	private IReadOnlyList<string>? m_A;

	private string? m_A;

	private readonly DispatcherTimer m_A;

	[CompilerGenerated]
	private Action? m_A;

	[CompilerGenerated]
	private Action<string>? m_A;

	[CompilerGenerated]
	private bool m_a;

	[CompilerGenerated]
	private global::b.K? m_A;

	internal Button A;

	internal TextBlock A;

	internal Grid A;

	internal Image A;

	internal Border A;

	internal ContentControl A;

	internal Border a;

	internal Grid a;

	internal TextBlock a;

	internal TextBlock B;

	internal Button a;

	internal TextBlock b;

	internal DockPanel A;

	internal Ellipse A;

	internal TextBlock C;

	internal TextBlock c;

	internal TextBlock D;

	internal TextBlock d;

	internal DockPanel a;

	internal TextBlock E;

	internal Button B;

	internal Button b;

	internal Button C;

	internal PremiumBadge A;

	internal TextBlock e;

	internal StackPanel A;

	internal TextBlock F;

	internal TextBlock f;

	internal ReceivedPreview A;

	internal ReceivedText A;

	internal ScrollViewer A;

	internal Border B;

	internal Button c;

	internal TextBlock G;

	internal TextBlock g;

	internal ItemsControl A;

	private bool m_B;

	private bool TextAlone
	{
		get
		{
			LanFileOffer lanFileOffer = this.m_A;
			if (lanFileOffer != null && lanFileOffer.Text != null)
			{
				IReadOnlyList<LanFile> files = lanFileOffer.Files;
				if (files != null)
				{
					return files.Count == 0;
				}
			}
			return false;
		}
	}

	public bool IsOpen
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
		[CompilerGenerated]
		private set
		{
			this.m_a = flag;
		}
	}

	public global::b.K? ReceivedHost
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = k;
		}
	}

	public event Action? Closed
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

	public event Action<string>? Activity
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

	public PhonePanel()
	{
		InitializeComponent();
		this.A.MaxTextHeight = 112.0;
		this.A.CopyAllRequested += delegate
		{
			OnPrimaryClick(this, new RoutedEventArgs());
		};
		this.m_A = new DispatcherTimer(TimeSpan.FromSeconds(1.2), DispatcherPriority.Normal, delegate
		{
			this.m_A.Stop();
			e();
		}, base.Dispatcher);
		this.m_A.Stop();
		A();
	}

	public void A()
	{
		this.A.Text = global::a.A.Phone_Title;
		this.c.Text = global::a.A.Phone_Step1;
		this.D.Text = global::a.A.Phone_Step2;
		this.d.Text = global::a.A.Phone_Step3;
		this.a.Content = global::a.A.Inbox_QrNew;
		this.B.Text = global::a.A.Phone_Connected;
		AutomationProperties.SetName(this.A, global::a.A.Detail_Close);
		AutomationProperties.SetName(this.A, global::a.A.Phone_QrLabel);
		D();
		if (this.m_A != null)
		{
			d();
		}
	}

	public void A(Func<Task<Inbox>> P_0)
	{
		this.m_A = P_0;
		if (!IsOpen)
		{
			IsOpen = true;
			c();
			if ((object)this.m_A == null || this.m_A.ExpiresAt - DateTimeOffset.UtcNow < TimeSpan.FromMinutes(1L))
			{
				b();
				return;
			}
			C();
			B();
		}
	}

	public IReadOnlyList<LanFileOffer> a()
	{
		IsOpen = false;
		Motion.WhileVisible(this.A, null, null);
		this.A.BeginAnimation(UIElement.OpacityProperty, null);
		List<LanFileOffer> list = new List<LanFileOffer>();
		if (this.m_A == Phase.Offered)
		{
			LanFileOffer lanFileOffer = this.m_A;
			if (lanFileOffer != null)
			{
				list.Add(lanFileOffer);
				this.m_A = null;
				A((global::A.S?)null);
				this.m_A = null;
				this.m_A = Phase.Waiting;
				goto IL_008d;
			}
		}
		Phase phase = this.m_A;
		if ((uint)(phase - 3) <= 1u)
		{
			F();
			this.m_A = null;
			this.m_A = Phase.Waiting;
		}
		goto IL_008d;
		IL_008d:
		list.AddRange(this.m_A);
		this.m_A.Clear();
		E();
		D();
		return list;
	}

	public void A(LanFileOffer P_0)
	{
		P_0.Expired += delegate
		{
			base.Dispatcher.BeginInvoke((Action)delegate
			{
				this.m_A.Remove(P_0);
				if (P_0 == this.m_A && this.m_A == Phase.Offered)
				{
					e();
				}
			});
		};
		bool flag = this.m_A == null;
		if (!flag)
		{
			Phase phase = this.m_A;
			bool flag2 = (uint)(phase - 3) <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			F();
			a(P_0);
		}
		else
		{
			this.m_A.Add(P_0);
		}
	}

	public void A(string? P_0)
	{
		this.m_A = P_0;
		D();
	}

	public void B()
	{
		Inbox inbox = this.m_A;
		if ((object)inbox != null && !this.m_A)
		{
			TimeSpan timeSpan = inbox.ExpiresAt - DateTimeOffset.UtcNow;
			bool flag = timeSpan <= TimeSpan.Zero;
			this.A.Opacity = (flag ? 0.15 : 1.0);
			this.A.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
			this.b.Text = (flag ? global::a.A.File_ExpiredShort : HubPanel.A(timeSpan));
			this.a.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private async void OnRenewClick(object sender, RoutedEventArgs e)
	{
		await b();
	}

	private async Task b()
	{
		if (this.m_A)
		{
			return;
		}
		Func<Task<Inbox>> func = this.m_A;
		if (func == null)
		{
			return;
		}
		this.m_A = true;
		this.A.Visibility = Visibility.Visible;
		this.A.Source = null;
		this.A.Visibility = Visibility.Collapsed;
		this.a.Visibility = Visibility.Collapsed;
		this.b.Text = string.Empty;
		try
		{
			this.m_A = await func();
			this.A.Source = global::a.k.A(this.m_A.Url.AbsoluteUri, true);
			C();
		}
		catch (ShareException)
		{
			this.m_A = null;
			this.b.Text = global::a.A.Inbox_QrFailed;
			this.a.Visibility = Visibility.Visible;
		}
		finally
		{
			this.m_A = false;
			this.A.Visibility = Visibility.Collapsed;
		}
		B();
	}

	private void C()
	{
		if (this.A.RenderTransform is ScaleTransform scaleTransform)
		{
			this.A.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 550.0, Motion.EaseOut, 300.0));
			scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(Motion.Enabled ? 0.85 : 1.0, 1.0, 550.0, Motion.Pop, 300.0));
			scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(Motion.Enabled ? 0.85 : 1.0, 1.0, 550.0, Motion.Pop, 300.0));
		}
	}

	private void c()
	{
		Transform renderTransform = this.A.RenderTransform;
		ScaleTransform A = renderTransform as ScaleTransform;
		if (A != null)
		{
			Motion.WhileVisible(this.A, delegate
			{
				DoubleAnimation animation = Motion.Ambient(new DoubleAnimation(1.0, 3.0, TimeSpan.FromMilliseconds(1600L))
				{
					RepeatBehavior = RepeatBehavior.Forever,
					EasingFunction = new QuadraticEase
					{
						EasingMode = EasingMode.EaseOut
					}
				});
				A.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
				A.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
				this.A.BeginAnimation(UIElement.OpacityProperty, Motion.Ambient(new DoubleAnimation(1.0, 0.0, TimeSpan.FromMilliseconds(1600L))
				{
					RepeatBehavior = RepeatBehavior.Forever
				}));
			}, delegate
			{
				A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
				A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
				this.A.BeginAnimation(UIElement.OpacityProperty, null);
			});
		}
	}

	private void D()
	{
		bool flag = this.m_A != null || this.m_A != null;
		object obj = this.m_A?.SenderName;
		if (obj == null)
		{
			string text = this.m_A;
			obj = ((text != null && text.Length > 0) ? text : global::a.A.Inbox_SomeDevice);
		}
		string text2 = (string)obj;
		this.a.Text = text2;
		this.C.Text = ((this.m_A != null) ? global::a.A.A(global::a.A.Phone_Uploading, text2) : global::a.A.Phone_Waiting);
		if (flag != (this.a.Visibility == Visibility.Visible))
		{
			this.a.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
			if (flag && this.a.RenderTransform is ScaleTransform scaleTransform)
			{
				this.a.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 350.0, Motion.EaseOut));
				scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo((!Motion.Enabled) ? 1 : 0, 1.0, 550.0, Motion.Pop, 100.0));
				scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo((!Motion.Enabled) ? 1 : 0, 1.0, 550.0, Motion.Pop, 100.0));
			}
		}
	}

	private void a(LanFileOffer P_0)
	{
		this.m_A = P_0;
		this.m_A = Phase.Offered;
		this.m_A = null;
		long A = 0L;
		this.m_A = P_0.Files.Select(delegate(LanFile lanFile)
		{
			global::b.i result = new global::b.i(lanFile, A);
			A += lanFile.Size;
			return result;
		}).ToList();
		this.A.ItemsSource = this.m_A;
		this.m_A.Stop();
		this.m_A = (TextAlone ? null : global::A.S.A(P_0));
		this.A(this.m_A);
		B(P_0);
		d();
		E();
		D();
	}

	private void d()
	{
		LanFileOffer lanFileOffer = this.m_A;
		if (lanFileOffer != null)
		{
			if (TextAlone)
			{
				b(lanFileOffer);
				return;
			}
			TextBlock textBlock = this.E;
			Button button = this.B;
			Button button2 = this.b;
			(string, string, string) tuple = this.m_A switch
			{
				Phase.Saved => (lanFileOffer.Text == null) ? (global::a.A.A(global::a.A.Phone_Saved, this.m_A.Count), global::a.A.Phone_ShowFolder, global::a.A.Phone_More) : (global::a.A.A(global::a.A.Text_PhoneReceived, this.m_A.Count), global::a.A.Phone_ShowFolder, global::a.A.Phone_More), 
				Phase.Failed => (global::a.A.Lan_ReceiveFailed, string.Empty, global::a.A.File_Done), 
				Phase.Receiving => (global::a.A.A(global::a.A.Phone_Receiving, Math.Min(this.m_A.Count((global::b.i P_0) => P_0.TickVisibility == Visibility.Visible) + 1, this.m_A.Count), this.m_A.Count), string.Empty, string.Empty), 
				_ => (lanFileOffer.Text == null) ? (((lanFileOffer.Files.Count == 1) ? global::a.A.A(global::a.A.Lan_OfferOne, lanFileOffer.SenderName) : global::a.A.A(global::a.A.Lan_OfferMany, lanFileOffer.SenderName, lanFileOffer.Files.Count)) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + global::C.e.A(lanFileOffer.TotalBytes), global::a.A.Lan_Decline, global::a.A.Lan_Download) : (global::a.A.A(global::a.A.Text_PhoneOfferMixed, lanFileOffer.SenderName, lanFileOffer.Files.Count), global::a.A.Lan_Decline, global::a.A.Lan_Download), 
			};
			object item = tuple.Item2;
			object item2 = tuple.Item3;
			textBlock.Text = tuple.Item1;
			button.Content = item;
			button2.Content = item2;
			button2 = this.B;
			Phase phase = this.m_A;
			bool flag = ((phase == Phase.Offered || phase == Phase.Saved) ? true : false);
			button2.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
			this.b.Visibility = ((this.m_A == Phase.Receiving) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private void E()
	{
		bool flag = this.m_A != null;
		if (flag != (this.a.Visibility == Visibility.Visible))
		{
			this.A.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
			this.a.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
			DockPanel obj = (flag ? this.a : this.A);
			TranslateTransform translateTransform = (TranslateTransform)(obj.RenderTransform = new TranslateTransform(0.0, 8.0));
			obj.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 350.0, Motion.EaseOut));
			translateTransform.BeginAnimation(TranslateTransform.YProperty, Motion.FromTo(8.0, 0.0, 350.0, Motion.EaseOut));
		}
	}

	private void e()
	{
		F();
		this.m_A = null;
		this.m_A = Phase.Waiting;
		if (this.m_A.Count > 0)
		{
			LanFileOffer lanFileOffer = this.m_A[0];
			this.m_A.RemoveAt(0);
			a(lanFileOffer);
		}
		else
		{
			E();
			D();
		}
	}

	private void OnSecondaryClick(object sender, RoutedEventArgs e)
	{
		if (this.m_A == Phase.Offered)
		{
			LanFileOffer lanFileOffer = this.m_A;
			if (lanFileOffer != null)
			{
				lanFileOffer.Decline();
				this.e();
				return;
			}
		}
		if (this.m_A == Phase.Saved)
		{
			IReadOnlyList<string> readOnlyList = this.m_A;
			if (readOnlyList != null && readOnlyList.Count >= 1)
			{
				string text = readOnlyList[0];
				global::A.o.b(text);
			}
		}
	}

	private async void OnPrimaryClick(object sender, RoutedEventArgs e)
	{
		Phase phase = this.m_A;
		if ((uint)(phase - 3) <= 1u)
		{
			this.e();
			return;
		}
		if (TextAlone && this.m_A == Phase.Offered)
		{
			LanFileOffer lanFileOffer = this.m_A;
			if (lanFileOffer != null)
			{
				if (!this.m_A.IsEnabled && global::c.a.A(this.A.CopyText))
				{
					lanFileOffer.AcceptAsync();
					this.m_A = Phase.Saved;
					this.b.Content = global::a.A.Text_Copied;
					this.B.IsEnabled = false;
					this.m_A?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asB());
					this.m_A.Start();
				}
				return;
			}
		}
		if (this.m_A != Phase.Offered)
		{
			return;
		}
		LanFileOffer A = this.m_A;
		if (A == null)
		{
			return;
		}
		this.m_A = Phase.Receiving;
		this.m_A.ForEach(delegate(global::b.i P_0)
		{
			P_0.A(0L);
		});
		this.A((global::A.S?)null);
		d();
		Progress<double> progress = new Progress<double>(delegate(double P_0)
		{
			D d = new D();
			d.A = (long)(P_0 * (double)A.TotalBytes);
			this.m_A.ForEach(d.A);
			if (A == this.m_A)
			{
				this.d();
			}
		});
		global::A.S s = this.m_A;
		IReadOnlyList<string> readOnlyList = ((s == null) ? (await A.AcceptAsync(progress)) : (await s.A(progress)));
		IReadOnlyList<string> readOnlyList2 = readOnlyList;
		if (A != this.m_A)
		{
			return;
		}
		this.m_A = readOnlyList2;
		this.m_A = ((readOnlyList2 != null && readOnlyList2.Count > 0) ? Phase.Saved : Phase.Failed);
		if (this.m_A == Phase.Saved)
		{
			this.m_A.ForEach(delegate(global::b.i P_0)
			{
				P_0.A(A.TotalBytes);
			});
			this.m_A?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asb());
		}
		d();
	}

	private void OnCloseClick(object sender, RoutedEventArgs e)
	{
		this.m_A?.Invoke();
	}

	private void A(global::A.S? P_0)
	{
		ReceivedKind receivedKind = P_0?.Kind ?? ReceivedKind.Other;
		bool flag = receivedKind == ReceivedKind.Picture;
		this.A.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		this.A.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		if (flag)
		{
			this.F.Text = P_0.File.Name;
			this.f.Text = global::C.e.A(P_0.File.Size);
		}
		DockPanel.SetDock(this.A, flag ? Dock.Top : Dock.Bottom);
		this.A.Visibility = ((receivedKind != ReceivedKind.Video || global::C.e.IsPremium) ? Visibility.Collapsed : Visibility.Visible);
		this.A.FixedHeight = 118.0;
		global::b.K receivedHost = ReceivedHost;
		if (receivedHost != null)
		{
			this.A.A(P_0, receivedHost, this.C);
		}
	}

	private void B(LanFileOffer P_0)
	{
		bool textAlone = TextAlone;
		this.A.Visibility = ((!textAlone) ? Visibility.Collapsed : Visibility.Visible);
		this.A.Visibility = (textAlone ? Visibility.Collapsed : this.A.Visibility);
		this.e.Visibility = ((!textAlone) ? Visibility.Collapsed : Visibility.Visible);
		this.B.Visibility = ((P_0.Text == null || textAlone) ? Visibility.Collapsed : Visibility.Visible);
		this.B.IsEnabled = true;
		string text = P_0.Text;
		if (text != null)
		{
			if (textAlone)
			{
				this.A.A(text, P_0.SenderName);
				int num = ReceivedText.B(text);
				this.e.Text = ((num == 1) ? global::a.A.A(global::a.A.Text_PhoneMetaOne, IslandWindow.e(text.Length)) : global::a.A.A(global::a.A.Text_PhoneMeta, num, IslandWindow.e(text.Length)));
			}
			else
			{
				G.Text = IslandWindow.a(text, 60);
				g.Text = global::a.A.A(global::a.A.Text_PickLine, IslandWindow.e(text.Length));
				this.c.Content = global::a.A.Text_Copy;
			}
		}
	}

	private void b(LanFileOffer P_0)
	{
		TextBlock textBlock = this.E;
		textBlock.Text = global::a.A.A(this.A.Shape switch
		{
			TextShape.Link => global::a.A.Text_OfferLink, 
			TextShape.Code => global::a.A.Text_OfferCode, 
			_ => global::a.A.Text_OfferText, 
		}, P_0.SenderName);
		this.B.Content = global::a.A.Lan_Decline;
		this.B.Visibility = Visibility.Visible;
		this.b.Visibility = Visibility.Visible;
		if (!this.m_A.IsEnabled)
		{
			this.b.Content = global::a.A.Text_Copy;
		}
	}

	private void OnTextRowCopy(object sender, RoutedEventArgs e)
	{
		string text = this.m_A?.Text;
		if (text != null && global::c.a.A(text))
		{
			global::B.o.A(this.c);
		}
	}

	private void F()
	{
		this.m_A?.Dispose();
		this.m_A = null;
		this.m_A.Stop();
		A((global::A.S?)null);
		ReceivedText receivedText = this.A;
		TextBlock textBlock = this.e;
		Visibility visibility = (this.B.Visibility = Visibility.Collapsed);
		Visibility visibility3 = (textBlock.Visibility = visibility);
		receivedText.Visibility = visibility3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_B)
		{
			this.m_B = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiq(), UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	internal Delegate A(Type P_0, string P_1)
	{
		return Delegate.CreateDelegate(P_0, this, P_1);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private void A(int P_0, object P_1)
	{
		switch (P_0)
		{
		case 1:
			this.A = (Button)P_1;
			this.A.Click += OnCloseClick;
			break;
		case 2:
			this.A = (TextBlock)P_1;
			break;
		case 3:
			this.A = (Grid)P_1;
			break;
		case 4:
			this.A = (Image)P_1;
			break;
		case 5:
			this.A = (Border)P_1;
			break;
		case 6:
			this.A = (ContentControl)P_1;
			break;
		case 7:
			this.a = (Border)P_1;
			break;
		case 8:
			this.a = (Grid)P_1;
			break;
		case 9:
			this.a = (TextBlock)P_1;
			break;
		case 10:
			this.B = (TextBlock)P_1;
			break;
		case 11:
			this.a = (Button)P_1;
			this.a.Click += OnRenewClick;
			break;
		case 12:
			this.b = (TextBlock)P_1;
			break;
		case 13:
			this.A = (DockPanel)P_1;
			break;
		case 14:
			this.A = (Ellipse)P_1;
			break;
		case 15:
			this.C = (TextBlock)P_1;
			break;
		case 16:
			this.c = (TextBlock)P_1;
			break;
		case 17:
			this.D = (TextBlock)P_1;
			break;
		case 18:
			this.d = (TextBlock)P_1;
			break;
		case 19:
			this.a = (DockPanel)P_1;
			break;
		case 20:
			this.E = (TextBlock)P_1;
			break;
		case 21:
			this.B = (Button)P_1;
			this.B.Click += OnSecondaryClick;
			break;
		case 22:
			this.b = (Button)P_1;
			this.b.Click += OnPrimaryClick;
			break;
		case 23:
			this.C = (Button)P_1;
			break;
		case 24:
			this.A = (PremiumBadge)P_1;
			break;
		case 25:
			this.e = (TextBlock)P_1;
			break;
		case 26:
			this.A = (StackPanel)P_1;
			break;
		case 27:
			this.F = (TextBlock)P_1;
			break;
		case 28:
			this.f = (TextBlock)P_1;
			break;
		case 29:
			this.A = (ReceivedPreview)P_1;
			break;
		case 30:
			this.A = (ReceivedText)P_1;
			break;
		case 31:
			this.A = (ScrollViewer)P_1;
			break;
		case 32:
			this.B = (Border)P_1;
			break;
		case 33:
			this.c = (Button)P_1;
			this.c.Click += OnTextRowCopy;
			break;
		case 34:
			G = (TextBlock)P_1;
			break;
		case 35:
			g = (TextBlock)P_1;
			break;
		case 36:
			this.A = (ItemsControl)P_1;
			break;
		default:
			this.m_B = true;
			break;
		}
	}

	void IComponentConnector.Connect(int P_0, object P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in A
		this.A(P_0, P_1);
	}

	[CompilerGenerated]
	private void f()
	{
		OnPrimaryClick(this, new RoutedEventArgs());
	}

	[CompilerGenerated]
	private void A(object? _, EventArgs P_1)
	{
		this.m_A.Stop();
		e();
	}
}

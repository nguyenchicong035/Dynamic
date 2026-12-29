using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.Core.Remote;
using a;

namespace CBoard.Windows.App.Views;

internal sealed class RemotePinDialog : Window, IComponentConnector
{
	public enum Mode
	{
		TurnOn,
		Change,
		Again
	}

	private sealed class a : EasingFunctionBase
	{
		protected override double EaseInCore(double t)
		{
			double num = t;
			for (int i = 0; i < 6; i++)
			{
				double num2 = A(num, 0.36, 0.19) - t;
				double num3 = a(num, 0.36, 0.19);
				if (Math.Abs(num3) < 1E-06)
				{
					break;
				}
				num -= num2 / num3;
			}
			return A(Math.Clamp(num, 0.0, 1.0), 0.07, 0.97);
		}

		protected override Freezable CreateInstanceCore()
		{
			return new a();
		}

		private static double A(double P_0, double P_1, double P_2)
		{
			return 3.0 * (1.0 - P_0) * (1.0 - P_0) * P_0 * P_1 + 3.0 * (1.0 - P_0) * P_0 * P_0 * P_2 + P_0 * P_0 * P_0;
		}

		private static double a(double P_0, double P_1, double P_2)
		{
			return 3.0 * (1.0 - P_0) * (1.0 - P_0) * P_1 + 6.0 * (1.0 - P_0) * P_0 * (P_2 - P_1) + 3.0 * P_0 * P_0 * (1.0 - P_2);
		}
	}

	[CompilerGenerated]
	private static class B
	{
		public static Func<char, bool> A;
	}

	private readonly Mode m_A;

	private string? m_A;

	private string? m_a;

	private string? m_B;

	internal Border A;

	internal ScaleTransform A;

	internal TextBlock A;

	internal TextBlock a;

	internal TextBlock B;

	internal StackPanel A;

	internal TranslateTransform A;

	internal PasswordBox A;

	internal StackPanel a;

	internal Path A;

	internal TextBlock b;

	internal Button A;

	internal Button a;

	private bool m_A;

	private RemotePinDialog(Mode mode)
	{
		this.m_A = mode;
		InitializeComponent();
		for (int i = 0; i < 6; i++)
		{
			this.A.Children.Add(new Border
			{
				Width = 44.0,
				Height = 52.0,
				Margin = new Thickness((i != 0) ? 8 : 0, 0.0, 0.0, 0.0),
				CornerRadius = new CornerRadius(12.0),
				Background = (Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR()),
				BorderThickness = new Thickness(1.5),
				BorderBrush = (Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba()),
				Child = new Ellipse
				{
					Width = 12.0,
					Height = 12.0,
					Fill = (Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as()),
					Visibility = Visibility.Hidden
				}
			});
		}
		this.A.Content = global::a.A.Remote_Cancel;
		AutomationProperties.SetName(this.A, global::a.A.Remote_PinField);
		base.Loaded += delegate
		{
			A(1);
			this.A.Focus();
			if (Motion.Enabled)
			{
				this.A.Opacity = 0.0;
				this.A.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(1.0, TimeSpan.FromMilliseconds(200L)));
				DoubleAnimation animation = new DoubleAnimation(0.96, 1.0, TimeSpan.FromMilliseconds(300L))
				{
					EasingFunction = new CubicEase
					{
						EasingMode = EasingMode.EaseOut
					}
				};
				this.A.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
				this.A.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
			}
		};
		base.MouseLeftButtonUp += delegate
		{
			this.A.Focus();
		};
	}

	public static string? A(Window P_0, Mode P_1)
	{
		RemotePinDialog remotePinDialog = new RemotePinDialog(P_1)
		{
			Owner = P_0
		};
		if (remotePinDialog.ShowDialog() != true)
		{
			return null;
		}
		return remotePinDialog.m_B;
	}

	private void A(int P_0)
	{
		this.A.Text = global::a.A.A(global::a.A.Remote_PinStep, P_0);
		this.a.Text = ((P_0 == 2) ? global::a.A.Remote_PinAgainTitle : ((this.m_A == Mode.TurnOn) ? global::a.A.Remote_PinSetTitle : global::a.A.Remote_PinNewTitle));
		TextBlock textBlock = this.B;
		string text;
		if (P_0 == 2)
		{
			text = global::a.A.Remote_PinAgainDesc;
		}
		else
		{
			string remote_PinSetDesc = global::a.A.Remote_PinSetDesc;
			text = remote_PinSetDesc + this.m_A switch
			{
				Mode.Change => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + global::a.A.Remote_PinChangeNote, 
				Mode.Again => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + global::a.A.Remote_PinAgainNote, 
				_ => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), 
			};
		}
		textBlock.Text = text;
		this.a.Content = ((P_0 == 1) ? global::a.A.Remote_Next : ((this.m_A == Mode.Change) ? global::a.A.Remote_SavePin : global::a.A.Remote_TurnOn));
		a();
		B();
	}

	private void OnPinChanged(object sender, RoutedEventArgs e)
	{
		string text = new string(this.A.Password.Where(char.IsAsciiDigit).ToArray());
		if (text != this.A.Password)
		{
			this.A.Password = text;
			return;
		}
		if (text.Length > 0 && this.m_a != null)
		{
			this.m_a = null;
			a();
		}
		B();
		if (text.Length == 6)
		{
			base.Dispatcher.BeginInvoke(new Action(A));
		}
	}

	private void OnNext(object sender, RoutedEventArgs e)
	{
		A();
	}

	private void A()
	{
		string password = this.A.Password;
		if (password.Length != 6)
		{
			return;
		}
		if (this.m_A == null)
		{
			if (RemotePin.Refuse(password) != null)
			{
				A(global::a.A.Remote_PinEasy);
				return;
			}
			this.m_A = password;
			this.A.Password = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
			A(2);
		}
		else if (password != this.m_A)
		{
			this.m_A = null;
			A(global::a.A.Remote_PinMismatch);
			A(1);
		}
		else
		{
			this.m_B = password;
			base.DialogResult = true;
		}
	}

	private void A(string P_0)
	{
		this.m_a = P_0;
		this.A.Password = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
		a();
		B();
		if (Motion.Enabled)
		{
			DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames
			{
				Duration = TimeSpan.FromMilliseconds(300L)
			};
			a easingFunction = new a();
			(double, double)[] array = new(double, double)[6]
			{
				(0.0, 0.0),
				(-6.0, 0.2),
				(6.0, 0.4),
				(-6.0, 0.6),
				(6.0, 0.8),
				(0.0, 1.0)
			};
			for (int i = 0; i < array.Length; i++)
			{
				var (value, percent) = array[i];
				doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(value, KeyTime.FromPercent(percent), easingFunction));
			}
			this.A.BeginAnimation(TranslateTransform.XProperty, doubleAnimationUsingKeyFrames);
		}
		AutomationProperties.SetName(this.A, global::a.A.Remote_PinField + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU() + P_0);
	}

	private void a()
	{
		bool flag = this.m_a != null;
		this.A.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		b.Text = this.m_a ?? ((this.m_A == null) ? global::a.A.Remote_PinHint : global::a.A.Remote_PinSame);
		b.Foreground = (Brush)FindResource(flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq());
		b.FontWeight = (flag ? FontWeights.SemiBold : FontWeights.Normal);
		if (!flag)
		{
			AutomationProperties.SetName(this.A, global::a.A.Remote_PinField);
		}
	}

	private void B()
	{
		int length = this.A.Password.Length;
		this.a.IsEnabled = length == 6;
		this.a.Opacity = ((length == 6) ? 1.0 : 0.45);
		for (int i = 0; i < this.A.Children.Count; i++)
		{
			Border obj = (Border)this.A.Children[i];
			obj.Child.Visibility = ((i >= length) ? Visibility.Hidden : Visibility.Visible);
			bool flag = i == length && this.m_a == null;
			obj.BorderThickness = new Thickness(flag ? 2.0 : 1.5);
			obj.BorderBrush = (Brush)FindResource((this.m_a != null) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar() : (flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba()));
		}
	}

	private void OnCancel(object sender, RoutedEventArgs e)
	{
		base.DialogResult = false;
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			base.DialogResult = false;
			e.Handled = true;
		}
		base.OnKeyDown(e);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_A)
		{
			this.m_A = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DV(), UriKind.Relative);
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
			this.A = (Border)P_1;
			break;
		case 2:
			this.A = (ScaleTransform)P_1;
			break;
		case 3:
			this.A = (TextBlock)P_1;
			break;
		case 4:
			this.a = (TextBlock)P_1;
			break;
		case 5:
			this.B = (TextBlock)P_1;
			break;
		case 6:
			this.A = (StackPanel)P_1;
			break;
		case 7:
			this.A = (TranslateTransform)P_1;
			break;
		case 8:
			this.A = (PasswordBox)P_1;
			this.A.PasswordChanged += OnPinChanged;
			break;
		case 9:
			this.a = (StackPanel)P_1;
			break;
		case 10:
			this.A = (Path)P_1;
			break;
		case 11:
			b = (TextBlock)P_1;
			break;
		case 12:
			this.A = (Button)P_1;
			this.A.Click += OnCancel;
			break;
		case 13:
			this.a = (Button)P_1;
			this.a.Click += OnNext;
			break;
		default:
			this.m_A = true;
			break;
		}
	}

	void IComponentConnector.Connect(int P_0, object P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in A
		this.A(P_0, P_1);
	}

	[CompilerGenerated]
	private void A(object P_0, RoutedEventArgs P_1)
	{
		A(1);
		this.A.Focus();
		if (Motion.Enabled)
		{
			this.A.Opacity = 0.0;
			this.A.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(1.0, TimeSpan.FromMilliseconds(200L)));
			DoubleAnimation animation = new DoubleAnimation(0.96, 1.0, TimeSpan.FromMilliseconds(300L))
			{
				EasingFunction = new CubicEase
				{
					EasingMode = EasingMode.EaseOut
				}
			};
			this.A.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
			this.A.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
		}
	}

	[CompilerGenerated]
	private void A(object P_0, MouseButtonEventArgs P_1)
	{
		this.A.Focus();
	}
}

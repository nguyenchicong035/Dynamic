using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Infrastructure;

namespace CBoard.Windows.App.Views;

internal sealed class PremiumBadge : UserControl, IComponentConnector
{
	private readonly Storyboard m_A;

	private bool m_A;

	[CompilerGenerated]
	private readonly bool m_a;

	internal Rectangle A;

	internal TranslateTransform A;

	internal ScaleTransform A;

	internal RotateTransform A;

	private bool B;

	public bool Still
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
		[CompilerGenerated]
		init
		{
			this.m_a = flag;
		}
	}

	public PremiumBadge()
	{
		InitializeComponent();
		this.m_A = (Storyboard)base.Resources[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DT()];
		base.Loaded += delegate
		{
			A();
		};
		base.IsVisibleChanged += delegate
		{
			A();
		};
		base.Unloaded += delegate
		{
			A();
		};
	}

	private void A()
	{
		bool flag = base.IsVisible && base.IsLoaded && Motion.Enabled && !Still;
		if (flag != this.m_A)
		{
			this.m_A = flag;
			if (flag)
			{
				this.m_A.Begin(this, isControllable: true);
			}
			else
			{
				this.m_A.Remove(this);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!B)
		{
			B = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dt(), UriKind.Relative);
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
			this.A = (Rectangle)P_1;
			break;
		case 2:
			this.A = (TranslateTransform)P_1;
			break;
		case 3:
			this.A = (ScaleTransform)P_1;
			break;
		case 4:
			this.A = (RotateTransform)P_1;
			break;
		default:
			B = true;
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
		A();
	}

	[CompilerGenerated]
	private void A(object P_0, DependencyPropertyChangedEventArgs P_1)
	{
		A();
	}

	[CompilerGenerated]
	private void a(object P_0, RoutedEventArgs P_1)
	{
		A();
	}
}

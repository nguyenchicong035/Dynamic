using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using a;

namespace CBoard.Windows.App.Views;

internal sealed class RemoteDriveDialog : Window, IComponentConnector
{
	internal TextBlock A;

	internal TextBlock a;

	internal TextBlock B;

	internal TextBlock b;

	internal TextBlock C;

	internal TextBlock c;

	internal TextBlock D;

	internal Button A;

	internal Button a;

	private bool m_A;

	private RemoteDriveDialog(string drive)
	{
		InitializeComponent();
		this.A.Text = global::a.A.A(global::a.A.Remote_DriveTitle, drive);
		this.a.Text = global::a.A.A(global::a.A.Remote_DriveWarn, drive);
		B.Text = global::a.A.Remote_NeverShown;
		b.Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DU() + global::a.A.Remote_NeverSystem;
		C.Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DU() + global::a.A.Remote_NeverAppData;
		c.Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DU() + global::a.A.Remote_NeverHidden;
		D.Text = global::a.A.Remote_DriveSmaller;
		this.A.Content = global::a.A.Remote_PickOther;
		a.Content = global::a.A.A(global::a.A.Remote_ShareDrive, drive);
		base.Loaded += delegate
		{
			this.A.Focus();
		};
	}

	public static bool A(Window P_0, string P_1)
	{
		return new RemoteDriveDialog(P_1)
		{
			Owner = P_0
		}.ShowDialog() == true;
	}

	private void OnOther(object sender, RoutedEventArgs e)
	{
		base.DialogResult = false;
	}

	private void OnShare(object sender, RoutedEventArgs e)
	{
		base.DialogResult = true;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_A)
		{
			this.m_A = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Du(), UriKind.Relative);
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
			this.A = (TextBlock)P_1;
			break;
		case 2:
			this.a = (TextBlock)P_1;
			break;
		case 3:
			B = (TextBlock)P_1;
			break;
		case 4:
			b = (TextBlock)P_1;
			break;
		case 5:
			C = (TextBlock)P_1;
			break;
		case 6:
			c = (TextBlock)P_1;
			break;
		case 7:
			D = (TextBlock)P_1;
			break;
		case 8:
			this.A = (Button)P_1;
			this.A.Click += OnOther;
			break;
		case 9:
			a = (Button)P_1;
			a.Click += OnShare;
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
		this.A.Focus();
	}
}

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using a;

namespace CBoard.Windows.App.Office;

internal sealed class PdfPasswordDialog : Window, IComponentConnector
{
	internal Border A;

	internal TextBlock A;

	internal TextBlock a;

	internal PasswordBox A;

	internal System.Windows.Shapes.Path A;

	internal TextBlock B;

	internal Button A;

	internal Button a;

	private bool m_A;

	internal string Password => this.A.Password;

	internal PdfPasswordDialog(Window? owner, string file, bool wrong)
	{
		InitializeComponent();
		if (owner != null && owner.IsVisible)
		{
			base.Owner = owner;
			base.WindowStartupLocation = WindowStartupLocation.Manual;
			base.SizeToContent = SizeToContent.Manual;
			base.Left = owner.Left;
			base.Top = owner.Top + 40.0;
			base.Width = owner.ActualWidth;
			base.Height = owner.ActualHeight - 40.0;
		}
		base.Title = global::a.A.Tools_PasswordTitle;
		this.A.Text = global::a.A.Tools_PasswordMessage;
		this.a.Text = System.IO.Path.GetFileName(file);
		B.Text = (wrong ? global::a.A.Tools_PasswordWrong : global::a.A.Tools_PasswordHint);
		if (wrong)
		{
			this.A.Visibility = Visibility.Visible;
			B.FontWeight = FontWeights.SemiBold;
			B.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar());
			this.A.SetResourceReference(Control.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar());
		}
		AutomationProperties.SetName(this.A, global::a.A.Tools_Password);
		this.A.Content = global::a.A.Tools_Cancel;
		a.Content = global::a.A.Tools_Open;
		base.Loaded += delegate
		{
			this.A.Focus();
			Z.A(this.A, 0.0, 0.0, 320.0);
		};
	}

	private void OnOpen(object sender, RoutedEventArgs e)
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
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBC(), UriKind.Relative);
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
			this.A = (TextBlock)P_1;
			break;
		case 3:
			this.a = (TextBlock)P_1;
			break;
		case 4:
			this.A = (PasswordBox)P_1;
			break;
		case 5:
			this.A = (System.Windows.Shapes.Path)P_1;
			break;
		case 6:
			B = (TextBlock)P_1;
			break;
		case 7:
			this.A = (Button)P_1;
			break;
		case 8:
			a = (Button)P_1;
			a.Click += OnOpen;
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
		Z.A(this.A, 0.0, 0.0, 320.0);
	}
}

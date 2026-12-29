using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Infrastructure;
using a;

namespace CBoard.Windows.App.Office;

internal sealed class PdfChangesDialog : Window, IComponentConnector
{
	[CompilerGenerated]
	private PdfChangesChoice m_A;

	internal Border A;

	internal TextBlock A;

	internal TextBlock a;

	internal Button A;

	internal Button a;

	internal Button B;

	private bool m_A;

	internal PdfChangesChoice Choice
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		private set
		{
			this.m_A = pdfChangesChoice;
		}
	}

	internal PdfChangesDialog(Window? owner, string path, PdfLeaveDialog kind)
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
		bool flag = (uint)(kind - 2) <= 1u;
		base.Title = (this.A.Text = (flag ? global::a.A.Tools_ReplaceTitle : global::a.A.Tools_UnsavedTitle));
		this.a.Text = global::a.A.A(flag ? global::a.A.Tools_ReplaceMessage : global::a.A.Tools_UnsavedMessage, Path.GetFileName(path));
		if (kind == PdfLeaveDialog.ReplaceSigned)
		{
			TextBlock textBlock = this.a;
			textBlock.Text = textBlock.Text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + global::a.A.Tools_SignaturesLost;
		}
		this.A.Content = global::a.A.Tools_Cancel;
		a.Content = (flag ? global::a.A.Tools_Replace : global::a.A.Tools_DontSave);
		if (flag)
		{
			a.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bf());
		}
		B.Content = global::a.A.Tools_SaveAs;
		base.Loaded += delegate
		{
			B.Focus();
			Z.A(this.A, 0.0, 0.0, 320.0, 0.0, Motion.Bounce);
		};
	}

	private void OnCancel(object sender, RoutedEventArgs e)
	{
		base.DialogResult = false;
	}

	private void OnDiscard(object sender, RoutedEventArgs e)
	{
		Choice = PdfChangesChoice.Discard;
		base.DialogResult = true;
	}

	private void OnSaveAs(object sender, RoutedEventArgs e)
	{
		Choice = PdfChangesChoice.SaveAs;
		base.DialogResult = true;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_A)
		{
			this.m_A = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaW(), UriKind.Relative);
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
			this.A = (Button)P_1;
			this.A.Click += OnCancel;
			break;
		case 5:
			a = (Button)P_1;
			a.Click += OnDiscard;
			break;
		case 6:
			B = (Button)P_1;
			B.Click += OnSaveAs;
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
		B.Focus();
		Z.A(this.A, 0.0, 0.0, 320.0, 0.0, Motion.Bounce);
	}
}

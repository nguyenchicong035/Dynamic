using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using a;

namespace CBoard.Windows.App.Views;

internal sealed class ConfirmDialog : Window, IComponentConnector
{
	[CompilerGenerated]
	private sealed class A
	{
		public ConfirmDialog A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.A.Focus();
		}
	}

	internal TextBlock A;

	internal TextBlock a;

	internal Button A;

	internal Button a;

	private bool m_A;

	private ConfirmDialog(Window? owner, string title, string message)
	{
		InitializeComponent();
		if (owner != null && owner.IsVisible)
		{
			base.Owner = owner;
		}
		else
		{
			base.WindowStartupLocation = WindowStartupLocation.CenterScreen;
		}
		base.Title = (this.A.Text = title);
		this.a.Text = message;
		base.MouseLeftButtonDown += delegate(object P_0, MouseButtonEventArgs P_1)
		{
			if (P_1.ButtonState == MouseButtonState.Pressed)
			{
				DragMove();
			}
		};
	}

	public static bool A(Window? owner, string P_1, string P_2, string P_3, bool P_4 = true)
	{
		ConfirmDialog A = new ConfirmDialog(owner, P_1, P_2);
		A.a.Content = P_3;
		A.A.Content = global::a.A.Dialog_Cancel;
		if (P_4)
		{
			A.a.Style = (Style)A.FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bf());
			A.Loaded += delegate
			{
				A.A.Focus();
			};
		}
		else
		{
			A.a.IsDefault = true;
		}
		return A.ShowDialog() == true;
	}

	public static void A(Window? owner, string P_1, string P_2)
	{
		ConfirmDialog confirmDialog = new ConfirmDialog(owner, P_1, P_2);
		confirmDialog.A.Visibility = Visibility.Collapsed;
		confirmDialog.a.Content = global::a.A.Dialog_Ok;
		Button button = confirmDialog.a;
		bool isDefault = (confirmDialog.a.IsCancel = true);
		button.IsDefault = isDefault;
		confirmDialog.ShowDialog();
	}

	private void OnConfirm(object sender, RoutedEventArgs e)
	{
		base.DialogResult = true;
	}

	private void OnCancel(object sender, RoutedEventArgs e)
	{
		base.DialogResult = false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_A)
		{
			this.m_A = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BG(), UriKind.Relative);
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
			this.A = (Button)P_1;
			this.A.Click += OnCancel;
			break;
		case 4:
			a = (Button)P_1;
			a.Click += OnConfirm;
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
	private void A(object P_0, MouseButtonEventArgs P_1)
	{
		if (P_1.ButtonState == MouseButtonState.Pressed)
		{
			DragMove();
		}
	}
}

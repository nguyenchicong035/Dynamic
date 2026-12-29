using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Infrastructure;
using a;

namespace CBoard.Windows.App.Office;

internal sealed class DiskFullDialog : Window, IComponentConnector
{
	[CompilerGenerated]
	private string? m_A;

	internal Border A;

	internal TextBlock A;

	internal TextBlock a;

	internal Button A;

	internal Button a;

	private bool m_A;

	internal string? Folder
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

	internal DiskFullDialog(Window? owner, string drive)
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
		base.Title = (this.A.Text = global::a.A.A(global::a.A.Tools_DiskTitle, drive));
		this.a.Text = global::a.A.Tools_DiskMessage;
		this.A.Content = global::a.A.Tools_CancelRest;
		a.Content = global::a.A.Tools_AnotherFolder;
		base.Loaded += delegate
		{
			a.Focus();
			Z.A(this.A, 0.0, 0.0, 320.0, 0.0, Motion.Bounce);
			if (Motion.Enabled)
			{
				ScaleTransform scaleTransform = new ScaleTransform();
				this.A.RenderTransform = scaleTransform;
				this.A.RenderTransformOrigin = new Point(0.5, 0.5);
				scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(0.94, 1.0, 320.0, Motion.Bounce));
				scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(0.94, 1.0, 320.0, Motion.Bounce));
			}
		};
	}

	private void OnChoose(object sender, RoutedEventArgs e)
	{
		string text = Z.a(this);
		if (text != null)
		{
			Folder = text;
			base.DialogResult = true;
		}
	}

	private void OnCancel(object sender, RoutedEventArgs e)
	{
		base.DialogResult = false;
	}

	private void OnKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			base.DialogResult = false;
			e.Handled = true;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_A)
		{
			this.m_A = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaR(), UriKind.Relative);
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
			((DiskFullDialog)P_1).PreviewKeyDown += OnKeyDown;
			break;
		case 2:
			this.A = (Border)P_1;
			break;
		case 3:
			this.A = (TextBlock)P_1;
			break;
		case 4:
			this.a = (TextBlock)P_1;
			break;
		case 5:
			this.A = (Button)P_1;
			this.A.Click += OnCancel;
			break;
		case 6:
			a = (Button)P_1;
			a.Click += OnChoose;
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
		a.Focus();
		Z.A(this.A, 0.0, 0.0, 320.0, 0.0, Motion.Bounce);
		if (Motion.Enabled)
		{
			ScaleTransform scaleTransform = new ScaleTransform();
			this.A.RenderTransform = scaleTransform;
			this.A.RenderTransformOrigin = new Point(0.5, 0.5);
			scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(0.94, 1.0, 320.0, Motion.Bounce));
			scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(0.94, 1.0, 320.0, Motion.Bounce));
		}
	}
}

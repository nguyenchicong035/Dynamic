using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.Office.Jobs;
using a;

namespace CBoard.Windows.App.Office;

internal sealed class JobsDrawer : UserControl, IComponentConnector
{
	[CompilerGenerated]
	private sealed class A
	{
		public JobsDrawer A;

		public OfficeJob A;

		internal void A(global::a.m P_0)
		{
			this.A.A(this.A.Id);
		}
	}

	private readonly JobRunner m_A;

	private readonly Action m_A;

	private readonly Dictionary<Guid, global::a.m> m_A = new Dictionary<Guid, global::a.m>();

	internal Button A;

	internal TextBlock A;

	internal TextBlock a;

	internal StackPanel A;

	internal Border A;

	internal Button a;

	private bool m_A;

	internal JobsDrawer(JobRunner runner, Action close)
	{
		InitializeComponent();
		this.m_A = runner;
		this.m_A = close;
		KeyboardNavigation.SetTabNavigation(this, KeyboardNavigationMode.Cycle);
		A();
	}

	internal void A(OfficeJob P_0)
	{
		if (!this.m_A.TryGetValue(P_0.Id, out global::a.m value))
		{
			value = new global::a.m(P_0.Inputs[0], this.m_A, delegate
			{
				A(P_0.Id);
			}, compact: true);
			this.m_A.Add(P_0.Id, value);
			this.A.Children.Insert(0, value);
		}
		value.a(P_0);
		this.a.Visibility = Visibility.Collapsed;
		this.A.Visibility = Visibility.Visible;
	}

	internal void A(Guid P_0)
	{
		if (this.m_A.Remove(P_0, out global::a.m value))
		{
			this.A.Children.Remove(value);
		}
		this.a.Visibility = ((this.m_A.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		this.A.Visibility = ((this.m_A.Count == 0) ? Visibility.Collapsed : Visibility.Visible);
	}

	internal void A()
	{
		this.A.Text = global::a.A.Tools_Jobs;
		this.a.Text = global::a.A.Tools_Empty;
		this.a.Content = global::a.A.Tools_Clear;
		AutomationProperties.SetName(this, global::a.A.Tools_Jobs);
		AutomationProperties.SetName(this.A, global::a.A.Tools_Close);
		foreach (global::a.m value in this.m_A.Values)
		{
			value.a();
		}
	}

	internal void a()
	{
		this.A.Focus();
	}

	private void OnClose(object sender, RoutedEventArgs e)
	{
		this.m_A();
	}

	private void OnClear(object sender, RoutedEventArgs e)
	{
		this.m_A.ClearFinished();
	}

	private void OnKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			this.m_A();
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
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aav(), UriKind.Relative);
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
			((JobsDrawer)P_1).PreviewKeyDown += OnKeyDown;
			break;
		case 2:
			this.A = (Button)P_1;
			this.A.Click += OnClose;
			break;
		case 3:
			this.A = (TextBlock)P_1;
			break;
		case 4:
			this.a = (TextBlock)P_1;
			break;
		case 5:
			this.A = (StackPanel)P_1;
			break;
		case 6:
			this.A = (Border)P_1;
			break;
		case 7:
			this.a = (Button)P_1;
			this.a.Click += OnClear;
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
}

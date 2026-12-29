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
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Views;
using a;
using b;

namespace CBoard.Windows.App.Office;

internal sealed class ToolInviteDialog : Window, IComponentConnector
{
	[CompilerGenerated]
	private sealed class A
	{
		public string A;

		public ToolInviteDialog A;

		public bool A;

		internal bool A(global::a.u P_0)
		{
			return P_0.Id == this.A;
		}

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.a.Focus();
			this.A.A.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 200.0, Motion.EaseOut));
			global::a.Z.A(this.A.A, 0.0, 0.0, 320.0, 0.0, Motion.Bounce);
			if (Motion.Enabled)
			{
				ScaleTransform scaleTransform = new ScaleTransform();
				this.A.A.RenderTransform = scaleTransform;
				this.A.A.RenderTransformOrigin = new Point(0.5, 0.5);
				scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(0.94, 1.0, 320.0, Motion.Bounce));
				scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(0.94, 1.0, 320.0, Motion.Bounce));
				if (!this.A)
				{
					DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames
					{
						BeginTime = TimeSpan.FromMilliseconds(80L)
					};
					doubleAnimationUsingKeyFrames.KeyFrames.Add(new DiscreteDoubleKeyFrame(0.6, KeyTime.FromTimeSpan(TimeSpan.Zero)));
					doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(1.08, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(300L)), Motion.Bounce));
					doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(1.0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(500L)), Motion.EaseOut));
					ScaleTransform obj = (ScaleTransform)this.A.A.RenderTransform;
					obj.BeginAnimation(ScaleTransform.ScaleXProperty, doubleAnimationUsingKeyFrames);
					obj.BeginAnimation(ScaleTransform.ScaleYProperty, doubleAnimationUsingKeyFrames);
				}
			}
		}
	}

	[CompilerGenerated]
	private bool m_A;

	internal Grid A;

	internal Border A;

	internal Grid a;

	internal PremiumBadge A;

	internal Border a;

	internal TextBlock A;

	internal TextBlock a;

	internal StackPanel A;

	internal TextBlock B;

	internal Button A;

	internal Button a;

	private bool a;

	internal bool Accepted
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		private set
		{
			this.m_A = flag;
		}
	}

	internal ToolInviteDialog(Window? owner, string tool, bool offline, string? kept)
	{
		ToolInviteDialog A = this;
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
		string name = global::a.V.All.First((global::a.u P_0) => P_0.Id == tool).Name;
		this.A.Content = global::a.A.Tools_NotNow;
		if (offline)
		{
			this.a.Visibility = Visibility.Collapsed;
			this.a.Visibility = Visibility.Visible;
			this.A.Text = global::a.A.Tools_OfflineTitle;
			this.a.Text = global::a.A.A(global::a.A.Tools_OfflineBody, name);
			this.A.Children.Add(this.A(new PremiumBadge
			{
				Width = 16.0,
				Height = 15.0,
				Still = true
			}, global::a.A.Tools_OfflinePremium));
			B.Visibility = Visibility.Collapsed;
			this.a.Content = global::a.A.Tools_TryAgain;
			this.a.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bN());
		}
		else
		{
			this.A.Text = global::a.A.A(global::a.A.Tools_InviteTitle, name);
			this.a.Text = global::a.A.A(global::a.A.Tools_InviteBody, name, ToolInviteDialog.A(tool));
			this.A.Children.Add(this.A(global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCw(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), 16.0, 2.0, 0.0), global::a.A.A(global::a.A.Tools_InviteNext, b.Z.A(DateTimeOffset.Now))));
			B.Text = global::a.A.Tools_InviteOthers;
			this.a.Content = global::a.A.Tools_Upgrade;
		}
		if (kept != null)
		{
			this.A.Children.Add(this.A(global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dr(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), 16.0, 2.0, 0.0), kept));
		}
		base.Title = this.A.Text;
		AutomationProperties.SetName(this, this.A.Text);
		AutomationProperties.SetHelpText(this, this.a.Text);
		AutomationProperties.SetName(this.a, (string)this.a.Content);
		AutomationProperties.SetName(this.A, global::a.A.Tools_NotNow);
		base.Loaded += delegate
		{
			A.a.Focus();
			A.A.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 200.0, Motion.EaseOut));
			global::a.Z.A(A.A, 0.0, 0.0, 320.0, 0.0, Motion.Bounce);
			if (Motion.Enabled)
			{
				ScaleTransform scaleTransform = new ScaleTransform();
				A.A.RenderTransform = scaleTransform;
				A.A.RenderTransformOrigin = new Point(0.5, 0.5);
				scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(0.94, 1.0, 320.0, Motion.Bounce));
				scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(0.94, 1.0, 320.0, Motion.Bounce));
				if (!offline)
				{
					DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames
					{
						BeginTime = TimeSpan.FromMilliseconds(80L)
					};
					doubleAnimationUsingKeyFrames.KeyFrames.Add(new DiscreteDoubleKeyFrame(0.6, KeyTime.FromTimeSpan(TimeSpan.Zero)));
					doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(1.08, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(300L)), Motion.Bounce));
					doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(1.0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(500L)), Motion.EaseOut));
					ScaleTransform obj = (ScaleTransform)A.A.RenderTransform;
					obj.BeginAnimation(ScaleTransform.ScaleXProperty, doubleAnimationUsingKeyFrames);
					obj.BeginAnimation(ScaleTransform.ScaleYProperty, doubleAnimationUsingKeyFrames);
				}
			}
		};
	}

	private static string A(string P_0)
	{
		if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN()))
		{
			if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO()))
			{
				if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ()))
				{
					if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo()))
					{
						if (P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBn())
						{
							return global::a.A.Tools_Verb_split_pdf;
						}
						return global::a.A.Tools_Verb_compress_pdf;
					}
					return global::a.A.Tools_Verb_merge_pdf;
				}
				return global::a.A.Tools_Verb_organize_pdf;
			}
			return global::a.A.Tools_Verb_pdf_to_word;
		}
		return global::a.A.Tools_Verb_pdf_to_pictures;
	}

	private FrameworkElement A(FrameworkElement P_0, string P_1)
	{
		P_0.Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
		P_0.VerticalAlignment = VerticalAlignment.Center;
		TextBlock textBlock = new TextBlock
		{
			Text = P_1,
			FontSize = 13.0,
			TextWrapping = TextWrapping.Wrap,
			VerticalAlignment = VerticalAlignment.Center
		};
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bZ());
		DockPanel dockPanel = new DockPanel
		{
			MinHeight = 40.0,
			Children = 
			{
				(UIElement)P_0,
				(UIElement)textBlock
			}
		};
		if (this.A.Children.Count == 0)
		{
			return dockPanel;
		}
		Border border = new Border();
		border.BorderThickness = new Thickness(0.0, 1.0, 0.0, 0.0);
		border.Child = dockPanel;
		border.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba());
		return border;
	}

	private void OnMain(object sender, RoutedEventArgs e)
	{
		Accepted = true;
		base.DialogResult = true;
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
		if (!a)
		{
			a = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCX(), UriKind.Relative);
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
			((ToolInviteDialog)P_1).PreviewKeyDown += OnKeyDown;
			break;
		case 2:
			this.A = (Grid)P_1;
			break;
		case 3:
			this.A = (Border)P_1;
			break;
		case 4:
			this.a = (Grid)P_1;
			break;
		case 5:
			this.A = (PremiumBadge)P_1;
			break;
		case 6:
			this.a = (Border)P_1;
			break;
		case 7:
			this.A = (TextBlock)P_1;
			break;
		case 8:
			this.a = (TextBlock)P_1;
			break;
		case 9:
			this.A = (StackPanel)P_1;
			break;
		case 10:
			B = (TextBlock)P_1;
			break;
		case 11:
			this.A = (Button)P_1;
			this.A.Click += OnCancel;
			break;
		case 12:
			this.a = (Button)P_1;
			this.a.Click += OnMain;
			break;
		default:
			a = true;
			break;
		}
	}

	void IComponentConnector.Connect(int P_0, object P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in A
		this.A(P_0, P_1);
	}
}

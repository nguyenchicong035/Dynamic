using System;
using System.Runtime.CompilerServices;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;

namespace CBoard.Windows.App.Island;

internal sealed class ToolsBarButton : Button
{
	private sealed class A(ToolsBarButton button) : ButtonAutomationPeer(this.m_A), IExpandCollapseProvider
	{
		[CompilerGenerated]
		private ToolsBarButton m_A = button;

		public ExpandCollapseState ExpandCollapseState
		{
			get
			{
				if (!this.button.Expanded())
				{
					return ExpandCollapseState.Collapsed;
				}
				return ExpandCollapseState.Expanded;
			}
		}

		public override object? GetPattern(PatternInterface patternInterface)
		{
			if (patternInterface != PatternInterface.ExpandCollapse)
			{
				return base.GetPattern(patternInterface);
			}
			return this;
		}

		public void Expand()
		{
			this.button.ExpandMenu();
		}

		public void Collapse()
		{
			this.button.CollapseMenu();
		}

		internal void A()
		{
			RaisePropertyChangedEvent(ExpandCollapsePatternIdentifiers.ExpandCollapseStateProperty, (!this.button.Expanded()) ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed, ExpandCollapseState);
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<bool> A;

		public static Action A;

		public static Action a;

		internal bool A()
		{
			return false;
		}

		internal void a()
		{
		}

		internal void B()
		{
		}
	}

	[CompilerGenerated]
	private Func<bool> m_A = () => false;

	[CompilerGenerated]
	private Action m_A = delegate
	{
	};

	[CompilerGenerated]
	private Action m_a = delegate
	{
	};

	internal Func<bool> Expanded
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = func;
		}
	}

	internal Action ExpandMenu
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = action;
		}
	}

	internal Action CollapseMenu
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
		[CompilerGenerated]
		set
		{
			this.m_a = action;
		}
	}

	protected override AutomationPeer OnCreateAutomationPeer()
	{
		return new A(this);
	}

	internal void A()
	{
		(UIElementAutomationPeer.FromElement(this) as A)?.A();
	}
}

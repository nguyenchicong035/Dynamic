using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using a;

namespace CBoard.Windows.App.Office;

internal sealed class PdfOrganizeCanvas : Canvas
{
	private sealed class A(PdfOrganizeCanvas owner) : FrameworkElementAutomationPeer(this.m_A), ISelectionProvider
	{
		[CompilerGenerated]
		private static class A
		{
			public static Func<global::a.p, AutomationPeer> A;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class a
		{
			public static readonly a A = new a();

			public static Func<global::a.p, int> A;

			internal int A(global::a.p P_0)
			{
				return P_0.TabIndex;
			}
		}

		[CompilerGenerated]
		private PdfOrganizeCanvas m_A = owner;

		public bool CanSelectMultiple => true;

		public bool IsSelectionRequired => false;

		protected override string GetClassNameCore()
		{
			return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqc();
		}

		protected override AutomationControlType GetAutomationControlTypeCore()
		{
			return AutomationControlType.List;
		}

		protected override bool IsControlElementCore()
		{
			return true;
		}

		protected override bool IsContentElementCore()
		{
			return true;
		}

		protected override List<AutomationPeer> GetChildrenCore()
		{
			return (from P_0 in this.owner.Children.OfType<global::a.p>().Concat(this.owner.SelectedTiles()).Distinct()
				orderby P_0.TabIndex
				select P_0).Select(UIElementAutomationPeer.CreatePeerForElement).ToList();
		}

		public override object? GetPattern(PatternInterface pattern)
		{
			if (pattern != PatternInterface.Selection)
			{
				return base.GetPattern(pattern);
			}
			return this;
		}

		public IRawElementProviderSimple[] GetSelection()
		{
			ResetChildrenCache();
			GetChildren();
			return (from P_0 in this.owner.SelectedTiles()
				select ProviderFromPeer(UIElementAutomationPeer.CreatePeerForElement(P_0))).ToArray();
		}

		[CompilerGenerated]
		private IRawElementProviderSimple A(global::a.p P_0)
		{
			return ProviderFromPeer(UIElementAutomationPeer.CreatePeerForElement(P_0));
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<global::a.p[]> A;

		internal global::a.p[] A()
		{
			return Array.Empty<global::a.p>();
		}
	}

	[CompilerGenerated]
	private Func<global::a.p[]> m_A = () => Array.Empty<global::a.p>();

	internal Func<global::a.p[]> SelectedTiles
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = a;
		}
	}

	protected override AutomationPeer OnCreateAutomationPeer()
	{
		return new A(this);
	}
}

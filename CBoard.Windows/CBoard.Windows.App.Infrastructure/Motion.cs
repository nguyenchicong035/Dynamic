using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Media.Animation;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;

namespace CBoard.Windows.App.Infrastructure;

public static class Motion
{
	private sealed class A(DependencyPropertyChangedEventHandler Handler, Action Stop) : IEquatable<A>
	{
		[CompilerGenerated]
		private readonly DependencyPropertyChangedEventHandler m_A;

		[CompilerGenerated]
		private readonly Action m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(A);
			}
		}

		public DependencyPropertyChangedEventHandler Handler
		{
			[CompilerGenerated]
			get
			{
				return this.Handler;
			}
			[CompilerGenerated]
			init
			{
				this.Handler = a;
			}
		}

		public Action Stop
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = a;
			}
		}

		public A(DependencyPropertyChangedEventHandler Handler, Action Stop)
		{
			this.m_A = Handler;
			this.m_A = Stop;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asN());
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BH());
			if (A(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool A(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asn());
			P_0.Append(Handler);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIi());
			P_0.Append(Stop);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(A? P_0, A? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(A? P_0, A? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<DependencyPropertyChangedEventHandler>.Default.GetHashCode(this.Handler)) * -1521134295 + EqualityComparer<Action>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as A);
		}

		[CompilerGenerated]
		public bool Equals(A? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<DependencyPropertyChangedEventHandler>.Default.Equals(this.Handler, other.Handler))
				{
					return EqualityComparer<Action>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public A A()
		{
			return new A(this);
		}

		[CompilerGenerated]
		private A(A original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out DependencyPropertyChangedEventHandler P_0, out Action P_1)
		{
			P_0 = Handler;
			P_1 = Stop;
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public UIElement A;

		public Action A;

		public Action a;

		internal void A(object P_0, DependencyPropertyChangedEventArgs P_1)
		{
			if (this.A.IsVisible)
			{
				this.A();
			}
			else
			{
				a();
			}
		}
	}

	private static readonly ConditionalWeakTable<UIElement, A> VisibleMotions = new ConditionalWeakTable<UIElement, A>();

	public static readonly CubicBezierEase SpringIsland = Frozen(new CubicBezierEase(0.32, 1.25, 0.5, 1.0));

	public static readonly CubicBezierEase Bounce = Frozen(new CubicBezierEase(0.34, 1.45, 0.64, 1.0));

	public static readonly CubicBezierEase SpringSoft = Frozen(new CubicBezierEase(0.3, 1.08, 0.5, 1.0));

	public static readonly CubicBezierEase EaseOut = Frozen(new CubicBezierEase(0.2, 0.7, 0.2, 1.0));

	public static readonly CubicBezierEase Pop = Frozen(new CubicBezierEase(0.34, 1.6, 0.64, 1.0));

	public static readonly CubicBezierEase RowIn = Frozen(new CubicBezierEase(0.34, 1.3, 0.64, 1.0));

	public static readonly CubicBezierEase ListIn = Frozen(new CubicBezierEase(0.2, 0.8, 0.2, 1.0));

	public static readonly CubicBezierEase Standard = Frozen(new CubicBezierEase(0.4, 0.0, 0.2, 1.0));

	public const int SlowLoopFps = 15;

	public static readonly Duration D200 = Ms(Enabled ? 200 : 0);

	public static readonly Duration D250 = Ms(Enabled ? 250 : 0);

	public static readonly Duration D300 = Ms(Enabled ? 300 : 0);

	public static readonly Duration D350 = Ms(Enabled ? 350 : 0);

	public static readonly Duration D400 = Ms(Enabled ? 400 : 0);

	public static readonly Duration D450 = Ms(Enabled ? 450 : 0);

	public static readonly Duration D600 = Ms(Enabled ? 600 : 0);

	public static bool Enabled
	{
		get
		{
			if (!SystemParameters.ClientAreaAnimation)
			{
				return SystemParameters.IsRemoteSession;
			}
			return true;
		}
	}

	public static void WhileVisible(UIElement element, Action? start, Action? stop)
	{
		if (VisibleMotions.TryGetValue(element, out A value))
		{
			element.IsVisibleChanged -= value.Handler;
			VisibleMotions.Remove(element);
			value.Stop();
		}
		if (start == null || stop == null)
		{
			return;
		}
		DependencyPropertyChangedEventHandler dependencyPropertyChangedEventHandler = delegate
		{
			if (element.IsVisible)
			{
				start();
			}
			else
			{
				stop();
			}
		};
		VisibleMotions.Add(element, new A(dependencyPropertyChangedEventHandler, stop));
		element.IsVisibleChanged += dependencyPropertyChangedEventHandler;
		if (element.IsVisible)
		{
			start();
		}
		else
		{
			stop();
		}
	}

	public static Duration Ms(double milliseconds)
	{
		return new Duration(TimeSpan.FromMilliseconds(milliseconds));
	}

	public static T Ambient<T>(T timeline, int fps = 30) where T : Timeline
	{
		Timeline.SetDesiredFrameRate(timeline, fps);
		return timeline;
	}

	public static DoubleAnimation To(double to, double milliseconds, IEasingFunction? ease = null, double delay = 0.0)
	{
		return new DoubleAnimation(to, Enabled ? Ms(milliseconds) : Ms(0.0))
		{
			EasingFunction = ease,
			BeginTime = TimeSpan.FromMilliseconds(Enabled ? delay : 0.0)
		};
	}

	public static DoubleAnimation FromTo(double from, double to, double milliseconds, IEasingFunction? ease = null, double delay = 0.0)
	{
		return new DoubleAnimation(from, to, Enabled ? Ms(milliseconds) : Ms(0.0))
		{
			EasingFunction = ease,
			BeginTime = TimeSpan.FromMilliseconds(Enabled ? delay : 0.0)
		};
	}

	private static CubicBezierEase Frozen(CubicBezierEase ease)
	{
		ease.Freeze();
		return ease;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed class GardenSnapshot(IReadOnlyList<GardenPlotView> Plots, int Current, GardenPace Today, DateOnly Since, string Ground = "meadow") : IEquatable<GardenSnapshot>
{
	[CompilerGenerated]
	private readonly IReadOnlyList<GardenPlotView> m_A;

	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly GardenPace m_A;

	[CompilerGenerated]
	private readonly DateOnly m_A;

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(GardenSnapshot);
		}
	}

	public IReadOnlyList<GardenPlotView> Plots
	{
		[CompilerGenerated]
		get
		{
			return this.Plots;
		}
		[CompilerGenerated]
		init
		{
			this.Plots = value;
		}
	}

	public int Current
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = value;
		}
	}

	public GardenPace Today
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = value;
		}
	}

	public DateOnly Since
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = value;
		}
	}

	public string Ground
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = value;
		}
	}

	public GardenSnapshot(IReadOnlyList<GardenPlotView> Plots, int Current, GardenPace Today, DateOnly Since, string Ground = "meadow")
	{
		this.m_A = Plots;
		this.m_A = Current;
		this.m_A = Today;
		this.m_A = Since;
		this.m_A = Ground;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CS());
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aW());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cs());
		P_0.Append(Plots);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CT());
		P_0.Append(Current.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ct());
		P_0.Append(Today.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CU());
		P_0.Append(Since.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cu());
		P_0.Append((object?)Ground);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(GardenSnapshot? left, GardenSnapshot? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(GardenSnapshot? left, GardenSnapshot? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<IReadOnlyList<GardenPlotView>>.Default.GetHashCode(this.Plots)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<GardenPace>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DateOnly>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as GardenSnapshot);
	}

	[CompilerGenerated]
	public bool Equals(GardenSnapshot? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<IReadOnlyList<GardenPlotView>>.Default.Equals(this.Plots, other.Plots) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<GardenPace>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<DateOnly>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<string>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private GardenSnapshot(GardenSnapshot original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyList<GardenPlotView> Plots, out int Current, out GardenPace Today, out DateOnly Since, out string Ground)
	{
		Plots = this.Plots;
		Current = this.Current;
		Today = this.Today;
		Since = this.Since;
		Ground = this.Ground;
	}
}

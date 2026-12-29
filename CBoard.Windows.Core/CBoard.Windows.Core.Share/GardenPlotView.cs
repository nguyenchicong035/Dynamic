using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed class GardenPlotView(string State, int Stage, int Wilt, string Species) : IEquatable<GardenPlotView>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly int a;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(GardenPlotView);
		}
	}

	public string State
	{
		[CompilerGenerated]
		get
		{
			return this.State;
		}
		[CompilerGenerated]
		init
		{
			this.State = value;
		}
	}

	public int Stage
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

	public int Wilt
	{
		[CompilerGenerated]
		get
		{
			return this.a;
		}
		[CompilerGenerated]
		init
		{
			this.a = value;
		}
	}

	public string Species
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
		[CompilerGenerated]
		init
		{
			a = value;
		}
	}

	public GardenPlotView(string State, int Stage, int Wilt, string Species)
	{
		this.m_A = State;
		this.m_A = Stage;
		this.a = Wilt;
		a = Species;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cp());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CQ());
		P_0.Append((object?)State);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cq());
		P_0.Append(Stage.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CR());
		P_0.Append(Wilt.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cr());
		P_0.Append((object?)Species);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(GardenPlotView? left, GardenPlotView? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(GardenPlotView? left, GardenPlotView? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.State)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as GardenPlotView);
	}

	[CompilerGenerated]
	public bool Equals(GardenPlotView? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.State, other.State) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.a, other.a))
			{
				return EqualityComparer<string>.Default.Equals(a, other.a);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private GardenPlotView(GardenPlotView original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.a = original.a;
		a = original.a;
	}

	[CompilerGenerated]
	public void Deconstruct(out string State, out int Stage, out int Wilt, out string Species)
	{
		State = this.State;
		Stage = this.Stage;
		Wilt = this.Wilt;
		Species = this.Species;
	}
}

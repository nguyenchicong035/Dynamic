using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public static class IncenseScene
{
	public sealed class Slot(int X, int Y, bool Back) : IEquatable<Slot>
	{
		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly int a;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(Slot);
			}
		}

		public int X
		{
			[CompilerGenerated]
			get
			{
				return this.X;
			}
			[CompilerGenerated]
			init
			{
				this.X = value;
			}
		}

		public int Y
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

		public bool Back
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

		public Slot(int X, int Y, bool Back)
		{
			this.m_A = X;
			a = Y;
			this.m_A = Back;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LX());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lx());
			P_0.Append(X.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LY());
			P_0.Append(Y.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ly());
			P_0.Append(Back.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Slot? left, Slot? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Slot? left, Slot? right)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.X)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as Slot);
		}

		[CompilerGenerated]
		public bool Equals(Slot? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(this.X, other.X) && EqualityComparer<int>.Default.Equals(a, other.a))
				{
					return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private Slot(Slot original)
		{
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void Deconstruct(out int X, out int Y, out bool Back)
		{
			X = this.X;
			Y = this.Y;
			Back = this.Back;
		}
	}

	public sealed class PlacedStick(IncenseStick Stick, int X, int Y, int Z, int BodyDip, bool Back, bool Mine, bool Ending, int PhaseMs, int MinutesLeft) : IEquatable<PlacedStick>
	{
		[CompilerGenerated]
		private readonly IncenseStick m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly int a;

		[CompilerGenerated]
		private readonly int B;

		[CompilerGenerated]
		private readonly int b;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly bool a;

		[CompilerGenerated]
		private readonly bool B;

		[CompilerGenerated]
		private readonly int C;

		[CompilerGenerated]
		private readonly int c;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(PlacedStick);
			}
		}

		public IncenseStick Stick
		{
			[CompilerGenerated]
			get
			{
				return this.Stick;
			}
			[CompilerGenerated]
			init
			{
				this.Stick = value;
			}
		}

		public int X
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

		public int Y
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

		public int Z
		{
			[CompilerGenerated]
			get
			{
				return this.B;
			}
			[CompilerGenerated]
			init
			{
				this.B = value;
			}
		}

		public int BodyDip
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
			[CompilerGenerated]
			init
			{
				b = value;
			}
		}

		public bool Back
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

		public bool Mine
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

		public bool Ending
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = value;
			}
		}

		public int PhaseMs
		{
			[CompilerGenerated]
			get
			{
				return C;
			}
			[CompilerGenerated]
			init
			{
				C = value;
			}
		}

		public int MinutesLeft
		{
			[CompilerGenerated]
			get
			{
				return c;
			}
			[CompilerGenerated]
			init
			{
				c = value;
			}
		}

		public PlacedStick(IncenseStick Stick, int X, int Y, int Z, int BodyDip, bool Back, bool Mine, bool Ending, int PhaseMs, int MinutesLeft)
		{
			this.m_A = Stick;
			this.m_A = X;
			this.a = Y;
			this.B = Z;
			b = BodyDip;
			this.m_A = Back;
			a = Mine;
			B = Ending;
			C = PhaseMs;
			c = MinutesLeft;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LZ());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LT());
			P_0.Append(Stick);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lz());
			P_0.Append(X.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LY());
			P_0.Append(Y.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lA());
			P_0.Append(Z.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.la());
			P_0.Append(BodyDip.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ly());
			P_0.Append(Back.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kC());
			P_0.Append(Mine.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lB());
			P_0.Append(Ending.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lb());
			P_0.Append(PhaseMs.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lC());
			P_0.Append(MinutesLeft.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(PlacedStick? left, PlacedStick? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(PlacedStick? left, PlacedStick? right)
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
			return (((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<IncenseStick>.Default.GetHashCode(this.Stick)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.B)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(c);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as PlacedStick);
		}

		[CompilerGenerated]
		public bool Equals(PlacedStick? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<IncenseStick>.Default.Equals(this.Stick, other.Stick) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.a, other.a) && EqualityComparer<int>.Default.Equals(this.B, other.B) && EqualityComparer<int>.Default.Equals(b, other.b) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(a, other.a) && EqualityComparer<bool>.Default.Equals(B, other.B) && EqualityComparer<int>.Default.Equals(C, other.C))
				{
					return EqualityComparer<int>.Default.Equals(c, other.c);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private PlacedStick(PlacedStick original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			this.B = original.B;
			b = original.b;
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
			C = original.C;
			c = original.c;
		}

		[CompilerGenerated]
		public void Deconstruct(out IncenseStick Stick, out int X, out int Y, out int Z, out int BodyDip, out bool Back, out bool Mine, out bool Ending, out int PhaseMs, out int MinutesLeft)
		{
			Stick = this.Stick;
			X = this.X;
			Y = this.Y;
			Z = this.Z;
			BodyDip = this.BodyDip;
			Back = this.Back;
			Mine = this.Mine;
			Ending = this.Ending;
			PhaseMs = this.PhaseMs;
			MinutesLeft = this.MinutesLeft;
		}
	}

	public sealed class PlacedStub(IncenseStick Stick, int X, int Y, int Z, int HeightDip) : IEquatable<PlacedStub>
	{
		[CompilerGenerated]
		private readonly IncenseStick m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly int a;

		[CompilerGenerated]
		private readonly int B;

		[CompilerGenerated]
		private readonly int b;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(PlacedStub);
			}
		}

		public IncenseStick Stick
		{
			[CompilerGenerated]
			get
			{
				return this.Stick;
			}
			[CompilerGenerated]
			init
			{
				this.Stick = value;
			}
		}

		public int X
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

		public int Y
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

		public int Z
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = value;
			}
		}

		public int HeightDip
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
			[CompilerGenerated]
			init
			{
				b = value;
			}
		}

		public PlacedStub(IncenseStick Stick, int X, int Y, int Z, int HeightDip)
		{
			this.m_A = Stick;
			this.m_A = X;
			a = Y;
			B = Z;
			b = HeightDip;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lc());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LT());
			P_0.Append(Stick);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lz());
			P_0.Append(X.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LY());
			P_0.Append(Y.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lA());
			P_0.Append(Z.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lD());
			P_0.Append(HeightDip.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(PlacedStub? left, PlacedStub? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(PlacedStub? left, PlacedStub? right)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<IncenseStick>.Default.GetHashCode(this.Stick)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(b);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as PlacedStub);
		}

		[CompilerGenerated]
		public bool Equals(PlacedStub? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<IncenseStick>.Default.Equals(this.Stick, other.Stick) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(a, other.a) && EqualityComparer<int>.Default.Equals(B, other.B))
				{
					return EqualityComparer<int>.Default.Equals(b, other.b);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private PlacedStub(PlacedStub original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
			b = original.b;
		}

		[CompilerGenerated]
		public void Deconstruct(out IncenseStick Stick, out int X, out int Y, out int Z, out int HeightDip)
		{
			Stick = this.Stick;
			X = this.X;
			Y = this.Y;
			Z = this.Z;
			HeightDip = this.HeightDip;
		}
	}

	public sealed class Arrangement(IReadOnlyList<PlacedStick> Sticks, IReadOnlyList<PlacedStub> Stubs, int More, bool Crowd, double Glow, PlacedStick? Mine) : IEquatable<Arrangement>
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<PlacedStick> m_A;

		[CompilerGenerated]
		private readonly IReadOnlyList<PlacedStub> m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private readonly PlacedStick? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(Arrangement);
			}
		}

		public IReadOnlyList<PlacedStick> Sticks
		{
			[CompilerGenerated]
			get
			{
				return this.Sticks;
			}
			[CompilerGenerated]
			init
			{
				this.Sticks = value;
			}
		}

		public IReadOnlyList<PlacedStub> Stubs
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

		public int More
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

		public bool Crowd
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

		public double Glow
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

		public PlacedStick? Mine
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

		public Arrangement(IReadOnlyList<PlacedStick> Sticks, IReadOnlyList<PlacedStub> Stubs, int More, bool Crowd, double Glow, PlacedStick? Mine)
		{
			this.m_A = Sticks;
			this.m_A = Stubs;
			this.m_A = More;
			this.m_A = Crowd;
			this.m_A = Glow;
			this.m_A = Mine;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ld());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lE());
			P_0.Append(Sticks);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.le());
			P_0.Append(Stubs);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lF());
			P_0.Append(More.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lf());
			P_0.Append(Crowd.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lG());
			P_0.Append(Glow.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kC());
			P_0.Append(Mine);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Arrangement? left, Arrangement? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Arrangement? left, Arrangement? right)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<IReadOnlyList<PlacedStick>>.Default.GetHashCode(this.Sticks)) * -1521134295 + EqualityComparer<IReadOnlyList<PlacedStub>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<PlacedStick>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as Arrangement);
		}

		[CompilerGenerated]
		public bool Equals(Arrangement? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<IReadOnlyList<PlacedStick>>.Default.Equals(this.Sticks, other.Sticks) && EqualityComparer<IReadOnlyList<PlacedStub>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<PlacedStick>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private Arrangement(Arrangement original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void Deconstruct(out IReadOnlyList<PlacedStick> Sticks, out IReadOnlyList<PlacedStub> Stubs, out int More, out bool Crowd, out double Glow, out PlacedStick? Mine)
		{
			Sticks = this.Sticks;
			Stubs = this.Stubs;
			More = this.More;
			Crowd = this.Crowd;
			Glow = this.Glow;
			Mine = this.Mine;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class C
	{
		public static readonly C A = new C();

		public static Func<IncenseStick, bool> A;

		public static Func<IncenseStick, DateTimeOffset> A;

		public static Func<IncenseStick, long> A;

		public static Func<IncenseStick, DateTimeOffset> a;

		public static Func<IncenseStick, long> a;

		public static Func<IncenseStick, DateTimeOffset> B;

		public static Func<IncenseStick, long> B;

		public static Func<IncenseStick, DateTimeOffset> b;

		public static Func<IncenseStick, long> b;

		public static Func<PlacedStick, int> A;

		public static Func<PlacedStub, int> A;

		internal bool A(IncenseStick P_0)
		{
			return !string.IsNullOrEmpty(P_0.Wish);
		}

		internal DateTimeOffset a(IncenseStick P_0)
		{
			return P_0.LitAt;
		}

		internal long B(IncenseStick P_0)
		{
			return P_0.Id;
		}

		internal DateTimeOffset b(IncenseStick P_0)
		{
			return P_0.LitAt;
		}

		internal long C(IncenseStick P_0)
		{
			return P_0.Id;
		}

		internal DateTimeOffset c(IncenseStick P_0)
		{
			return P_0.LitAt;
		}

		internal long D(IncenseStick P_0)
		{
			return P_0.Id;
		}

		internal DateTimeOffset d(IncenseStick P_0)
		{
			return P_0.LitAt;
		}

		internal long E(IncenseStick P_0)
		{
			return P_0.Id;
		}

		internal int A(PlacedStick P_0)
		{
			return P_0.Z;
		}

		internal int A(PlacedStub P_0)
		{
			return P_0.Z;
		}

		internal Slot A(int P_0)
		{
			int num = 58 + P_0 * 3 % 7;
			double num2 = (double)(num - 61) / 4.3;
			double num3 = 37.0 * Math.Sqrt(Math.Max(0.0, 1.0 - num2 * num2));
			return new Slot((int)Math.Round(80.0 + ((double)P_0 * 0.618 % 1.0 * 2.0 - 1.0) * num3 * 0.92, MidpointRounding.AwayFromZero), num, Back: false);
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public char[] A;

		internal bool A(char P_0)
		{
			return !((ReadOnlySpan<char>)this.A).Contains(P_0);
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public DateTimeOffset A;

		public TimeSpan A;

		public string A;

		public HashSet<int> A;

		internal bool A(IncenseStick P_0)
		{
			return IsBurning(P_0, this.A, this.A);
		}

		internal bool a(IncenseStick P_0)
		{
			return P_0.Uid == this.A;
		}

		internal bool B(IncenseStick P_0)
		{
			return P_0.Uid != this.A;
		}

		internal bool b(IncenseStick P_0)
		{
			return !IsBurning(P_0, this.A, this.A);
		}

		internal PlacedStub C(IncenseStick P_0)
		{
			int num = (int)(IncenseScene.A(P_0.Uid + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gY() + P_0.LitAt.ToUnixTimeMilliseconds().ToString(CultureInfo.InvariantCulture)) % 30);
			while (!this.A.Add(num))
			{
				num = (num + 1) % 30;
			}
			Slot slot = IncenseScene.a[num];
			int num2 = (int)Math.Round(2.0 + (double)(IncenseScene.A(IncenseScene.A(P_0) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lg()) % 1000) / 1000.0 * 4.99, MidpointRounding.AwayFromZero);
			return new PlacedStub(P_0, slot.X * 2, slot.Y * 2, slot.Y * 4 - 1, num2 * 2);
		}
	}

	public const int MaxDrawn = 24;

	public const int MaxStubs = 30;

	public const int StickBodyPixels = 34;

	[CompilerGenerated]
	private static readonly IReadOnlyList<Slot> m_A = A();

	private static readonly IReadOnlyList<Slot> a = Enumerable.Range(0, 30).Select(delegate(int P_0)
	{
		int num = 58 + P_0 * 3 % 7;
		double num2 = (double)(num - 61) / 4.3;
		double num3 = 37.0 * Math.Sqrt(Math.Max(0.0, 1.0 - num2 * num2));
		return new Slot((int)Math.Round(80.0 + ((double)P_0 * 0.618 % 1.0 * 2.0 - 1.0) * num3 * 0.92, MidpointRounding.AwayFromZero), num, Back: false);
	}).ToList();

	public static IReadOnlyList<Slot> Slots
	{
		[CompilerGenerated]
		get
		{
			return IncenseScene.m_A;
		}
	}

	private static List<Slot> A()
	{
		(int, int[], bool)[] array = new(int, int[], bool)[3]
		{
			(64, new int[8] { -6, 6, -12, 12, -18, 18, -24, 24 }, false),
			(61, new int[8] { -3, 3, -9, 9, -16, 16, -24, 24 }, false),
			(58, new int[7] { 0, -6, 6, -12, 12, -18, 18 }, true)
		};
		List<Slot> list = new List<Slot>
		{
			new Slot(80, 64, Back: false)
		};
		for (int i = 0; i < 8; i++)
		{
			int[] array2 = new int[3] { 1, 0, 2 };
			foreach (int num in array2)
			{
				if (i < array[num].Item2.Length)
				{
					list.Add(new Slot(80 + array[num].Item2[i], array[num].Item1, array[num].Item3));
				}
			}
		}
		return list;
	}

	internal static uint A(string P_0)
	{
		uint num = 2166136261u;
		foreach (Rune item in P_0.EnumerateRunes())
		{
			num ^= (uint)item.Value;
			num *= 16777619;
		}
		return num;
	}

	private static string A(IncenseStick P_0)
	{
		return P_0.Uid + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cN() + P_0.LitAt.ToUnixTimeMilliseconds().ToString(CultureInfo.InvariantCulture);
	}

	public static IReadOnlyList<IncenseStick> PictureWishes(IEnumerable<IncenseStick> sticks, int count)
	{
		return (from P_0 in sticks
			where !string.IsNullOrEmpty(P_0.Wish)
			orderby P_0.LitAt descending, P_0.Id descending
			select P_0).Take(count).ToList();
	}

	public static string PictureFileName(string room, DateTime day)
	{
		char[] A = Path.GetInvalidFileNameChars();
		string text = new string(room.Where((char P_0) => !((ReadOnlySpan<char>)A).Contains(P_0)).ToArray()).Trim().TrimEnd('.');
		if (text.Length <= 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cn());
			defaultInterpolatedStringHandler.AppendFormatted(day, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BZ());
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cO());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler2.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cn());
		defaultInterpolatedStringHandler2.AppendFormatted(text);
		defaultInterpolatedStringHandler2.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ce());
		defaultInterpolatedStringHandler2.AppendFormatted(day, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BZ());
		defaultInterpolatedStringHandler2.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cO());
		return defaultInterpolatedStringHandler2.ToStringAndClear();
	}

	public static bool IsBurning(IncenseStick stick, DateTimeOffset now, TimeSpan burn)
	{
		return stick.LitAt + burn > now;
	}

	public static int MinutesLeft(DateTimeOffset litAt, DateTimeOffset now, TimeSpan burn)
	{
		return Math.Max(1, (int)Math.Ceiling((litAt + burn - now).TotalMinutes));
	}

	public static Arrangement Arrange(IEnumerable<IncenseStick> sticks, string me, DateTimeOffset now, TimeSpan burn)
	{
		List<IncenseStick> source = (from P_0 in sticks
			orderby P_0.LitAt descending, P_0.Id descending
			select P_0).ToList();
		List<IncenseStick> list = source.Where((IncenseStick P_0) => IsBurning(P_0, now, burn)).ToList();
		IncenseStick incenseStick = list.FirstOrDefault((IncenseStick P_0) => P_0.Uid == me);
		List<IncenseStick> list2 = (from P_0 in list.Where((IncenseStick P_0) => P_0.Uid != me).Take(((object)incenseStick == null) ? 24 : 23)
			orderby P_0.LitAt, P_0.Id
			select P_0).ToList();
		HashSet<int> hashSet = new HashSet<int>();
		if ((object)incenseStick != null)
		{
			hashSet.Add(0);
		}
		List<PlacedStick> list3 = new List<PlacedStick>();
		foreach (IncenseStick item in list2)
		{
			uint num = IncenseScene.A(IncenseScene.A(item));
			int num2 = 1 + (int)Math.Floor(Math.Pow((double)(num % 1000) / 1000.0, 1.7) * 23.0);
			while (!hashSet.Add(num2))
			{
				num2 = ((num2 >= 23) ? (((object)incenseStick != null) ? 1 : 0) : (num2 + 1));
			}
			list3.Add(IncenseScene.A(item, Slots[num2], false, now, burn));
		}
		PlacedStick placedStick = (((object)incenseStick == null) ? null : IncenseScene.A(incenseStick, Slots[0], true, now, burn));
		if ((object)placedStick != null)
		{
			list3.Add(placedStick);
		}
		HashSet<int> A = new HashSet<int>();
		List<PlacedStub> source2 = (from P_0 in source.Where((IncenseStick P_0) => !IsBurning(P_0, now, burn)).Take(30)
			orderby P_0.LitAt, P_0.Id
			select P_0).Select(delegate(IncenseStick P_0)
		{
			int num3 = (int)(IncenseScene.A(P_0.Uid + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gY() + P_0.LitAt.ToUnixTimeMilliseconds().ToString(CultureInfo.InvariantCulture)) % 30);
			while (!A.Add(num3))
			{
				num3 = (num3 + 1) % 30;
			}
			Slot slot = a[num3];
			int num4 = (int)Math.Round(2.0 + (double)(IncenseScene.A(IncenseScene.A(P_0) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lg()) % 1000) / 1000.0 * 4.99, MidpointRounding.AwayFromZero);
			return new PlacedStub(P_0, slot.X * 2, slot.Y * 2, slot.Y * 4 - 1, num4 * 2);
		}).ToList();
		return new Arrangement(list3.OrderBy((PlacedStick P_0) => P_0.Z).ToList(), source2.OrderBy((PlacedStub P_0) => P_0.Z).ToList(), list.Count - list3.Count, list3.Count > 8, Math.Min(1.0, (double)list.Count / 6.0), placedStick);
	}

	private static PlacedStick A(IncenseStick P_0, Slot P_1, bool P_2, DateTimeOffset P_3, TimeSpan P_4)
	{
		double num = Math.Clamp((P_3 - P_0.LitAt) / P_4, 0.0, 1.0);
		int bodyDip = (int)Math.Round(34.0 * (1.0 - num), MidpointRounding.AwayFromZero) * 2;
		int phaseMs = (int)(300 * (A(P_0.Uid + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.co()) % 4));
		return new PlacedStick(P_0, P_1.X * 2, P_1.Y * 2, P_1.Y * 4 + (P_2 ? 1 : 0), bodyDip, P_1.Back, P_2, num > 0.85, phaseMs, MinutesLeft(P_0.LitAt, P_3, P_4));
	}
}

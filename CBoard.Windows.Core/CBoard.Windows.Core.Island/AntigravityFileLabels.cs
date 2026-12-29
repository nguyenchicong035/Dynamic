using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public sealed class AntigravityFileLabels(string OutsideWorkspace, string Gitignored, string Directory, string File) : IEquatable<AntigravityFileLabels>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly string b;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(AntigravityFileLabels);
		}
	}

	public string OutsideWorkspace
	{
		[CompilerGenerated]
		get
		{
			return this.OutsideWorkspace;
		}
		[CompilerGenerated]
		init
		{
			this.OutsideWorkspace = value;
		}
	}

	public string Gitignored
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

	public string Directory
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

	public string File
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

	public AntigravityFileLabels(string OutsideWorkspace, string Gitignored, string Directory, string File)
	{
		this.m_A = OutsideWorkspace;
		a = Gitignored;
		B = Directory;
		b = File;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IG());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ig());
		P_0.Append((object?)OutsideWorkspace);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IH());
		P_0.Append((object?)Gitignored);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ih());
		P_0.Append((object?)Directory);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.II());
		P_0.Append((object?)File);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(AntigravityFileLabels? left, AntigravityFileLabels? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(AntigravityFileLabels? left, AntigravityFileLabels? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.OutsideWorkspace)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as AntigravityFileLabels);
	}

	[CompilerGenerated]
	public bool Equals(AntigravityFileLabels? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.OutsideWorkspace, other.OutsideWorkspace) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B))
			{
				return EqualityComparer<string>.Default.Equals(b, other.b);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private AntigravityFileLabels(AntigravityFileLabels original)
	{
		this.m_A = original.m_A;
		a = original.a;
		B = original.B;
		b = original.b;
	}

	[CompilerGenerated]
	public void Deconstruct(out string OutsideWorkspace, out string Gitignored, out string Directory, out string File)
	{
		OutsideWorkspace = this.OutsideWorkspace;
		Gitignored = this.Gitignored;
		Directory = this.Directory;
		File = this.File;
	}
}

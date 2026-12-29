using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Jobs;

public sealed class JobContext
{
	internal sealed class A(string Path, string DesiredName, string? SourceInput) : IEquatable<A>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(A);
			}
		}

		public string Path
		{
			[CompilerGenerated]
			get
			{
				return this.Path;
			}
			[CompilerGenerated]
			init
			{
				this.Path = text;
			}
		}

		public string DesiredName
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = text;
			}
		}

		public string? SourceInput
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = b;
			}
		}

		public A(string Path, string DesiredName, string? SourceInput)
		{
			this.m_A = Path;
			a = DesiredName;
			B = SourceInput;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hf());
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.B());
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
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FL());
			P_0.Append((object?)Path);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hG());
			P_0.Append((object?)DesiredName);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hg());
			P_0.Append((object?)SourceInput);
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Path)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Path, other.Path) && EqualityComparer<string>.Default.Equals(a, other.a))
				{
					return EqualityComparer<string>.Default.Equals(B, other.B);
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
			a = original.a;
			B = original.B;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out string? SourceInput)
		{
			P_0 = Path;
			P_1 = DesiredName;
			SourceInput = this.SourceInput;
		}
	}

	private readonly object m_A = new object();

	private readonly Action<double> m_A;

	private readonly List<A> m_A = new List<A>();

	private bool m_A;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> m_A;

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly object? a;

	[CompilerGenerated]
	private object? B;

	public IReadOnlyList<string> Inputs
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
	}

	public string WorkFolder
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
	}

	public object? Options
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
	}

	public object? Result
	{
		[CompilerGenerated]
		get
		{
			return B;
		}
		[CompilerGenerated]
		private set
		{
			B = b;
		}
	}

	internal JobContext(IReadOnlyList<string> inputs, string workFolder, Action<double> report, object? options = null)
	{
		this.m_A = inputs;
		this.m_A = workFolder;
		this.m_A = report;
		a = options;
	}

	public void SetResult(object result)
	{
		Result = result;
	}

	public void Report(double progress)
	{
		this.m_A(progress);
	}

	public string Produce(string desiredFileName, string? sourceInput = null)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(desiredFileName, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EJ());
		bool flag = Path.GetFileName(desiredFileName) != desiredFileName;
		if (!flag)
		{
			bool flag2 = ((desiredFileName == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as() || desiredFileName == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ej()) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EK(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EJ());
		}
		string extension = Path.GetExtension(desiredFileName);
		if (extension.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		lock (this.m_A)
		{
			if (this.m_A)
			{
				throw new InvalidOperationException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ek());
			}
			string text = Path.Combine(WorkFolder, Guid.NewGuid().ToString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.L()) + extension);
			this.m_A.Add(new A(text, desiredFileName, sourceInput));
			return text;
		}
	}

	internal A[] A()
	{
		lock (this.m_A)
		{
			this.m_A = true;
			return this.m_A.ToArray();
		}
	}
}

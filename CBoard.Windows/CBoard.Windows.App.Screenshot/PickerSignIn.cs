using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;

namespace CBoard.Windows.App.Screenshot;

internal sealed class PickerSignIn(string Text, string Button) : IEquatable<PickerSignIn>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PickerSignIn);
		}
	}

	public string Text
	{
		[CompilerGenerated]
		get
		{
			return this.Text;
		}
		[CompilerGenerated]
		init
		{
			this.Text = text;
		}
	}

	public string Button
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

	public PickerSignIn(string Text, string Button)
	{
		this.m_A = Text;
		a = Button;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EX());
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
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ew());
		P_0.Append((object?)Text);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ex());
		P_0.Append((object?)Button);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PickerSignIn? P_0, PickerSignIn? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(PickerSignIn? P_0, PickerSignIn? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Text)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PickerSignIn);
	}

	[CompilerGenerated]
	public bool Equals(PickerSignIn? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Text, other.Text))
			{
				return EqualityComparer<string>.Default.Equals(a, other.a);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public PickerSignIn A()
	{
		return new PickerSignIn(this);
	}

	[CompilerGenerated]
	private PickerSignIn(PickerSignIn original)
	{
		this.m_A = original.m_A;
		a = original.a;
	}

	[CompilerGenerated]
	public void A(out string P_0, out string P_1)
	{
		P_0 = Text;
		P_1 = Button;
	}
}

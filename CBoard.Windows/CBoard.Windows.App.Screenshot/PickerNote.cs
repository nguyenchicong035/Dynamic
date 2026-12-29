using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;

namespace CBoard.Windows.App.Screenshot;

internal sealed class PickerNote(string Text) : IEquatable<PickerNote>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PickerNote);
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
			this.Text = a;
		}
	}

	public PickerNote(string Text)
	{
		this.m_A = Text;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EW());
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
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PickerNote? P_0, PickerNote? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(PickerNote? P_0, PickerNote? P_1)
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
		return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Text);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PickerNote);
	}

	[CompilerGenerated]
	public bool Equals(PickerNote? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract)
			{
				return EqualityComparer<string>.Default.Equals(this.Text, other.Text);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public PickerNote A()
	{
		return new PickerNote(this);
	}

	[CompilerGenerated]
	private PickerNote(PickerNote original)
	{
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void A(out string P_0)
	{
		P_0 = Text;
	}
}

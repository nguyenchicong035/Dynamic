using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;

namespace CBoard.Windows.App.Island;

public sealed class CommentRow(string Key, long? Id, string Uid, string Name, string? Initial, string? Avatar, string When, string Text, double TextSize, double TextLine, double Opacity, Visibility FailedShown, string FailedText, string RetryText, string DiscardText, Visibility DeleteShown, string DeleteTip, string DeleteLabel, string Spoken) : IEquatable<CommentRow>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly long? m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly string? b;

	[CompilerGenerated]
	private readonly string? C;

	[CompilerGenerated]
	private readonly string c;

	[CompilerGenerated]
	private readonly string D;

	[CompilerGenerated]
	private readonly double m_A;

	[CompilerGenerated]
	private readonly double a;

	[CompilerGenerated]
	private readonly double B;

	[CompilerGenerated]
	private readonly Visibility m_A;

	[CompilerGenerated]
	private readonly string d;

	[CompilerGenerated]
	private readonly string E;

	[CompilerGenerated]
	private readonly string e;

	[CompilerGenerated]
	private readonly Visibility a;

	[CompilerGenerated]
	private readonly string F;

	[CompilerGenerated]
	private readonly string f;

	[CompilerGenerated]
	private readonly string G;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CommentRow);
		}
	}

	public string Key
	{
		[CompilerGenerated]
		get
		{
			return this.Key;
		}
		[CompilerGenerated]
		init
		{
			this.Key = value;
		}
	}

	public long? Id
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

	public string Uid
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

	public string Name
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

	public string? Initial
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

	public string? Avatar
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

	public string When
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

	public string Text
	{
		[CompilerGenerated]
		get
		{
			return D;
		}
		[CompilerGenerated]
		init
		{
			D = value;
		}
	}

	public double TextSize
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

	public double TextLine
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

	public double Opacity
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

	public Visibility FailedShown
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

	public string FailedText
	{
		[CompilerGenerated]
		get
		{
			return d;
		}
		[CompilerGenerated]
		init
		{
			d = value;
		}
	}

	public string RetryText
	{
		[CompilerGenerated]
		get
		{
			return E;
		}
		[CompilerGenerated]
		init
		{
			E = value;
		}
	}

	public string DiscardText
	{
		[CompilerGenerated]
		get
		{
			return e;
		}
		[CompilerGenerated]
		init
		{
			e = value;
		}
	}

	public Visibility DeleteShown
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

	public string DeleteTip
	{
		[CompilerGenerated]
		get
		{
			return F;
		}
		[CompilerGenerated]
		init
		{
			F = value;
		}
	}

	public string DeleteLabel
	{
		[CompilerGenerated]
		get
		{
			return f;
		}
		[CompilerGenerated]
		init
		{
			f = value;
		}
	}

	public string Spoken
	{
		[CompilerGenerated]
		get
		{
			return G;
		}
		[CompilerGenerated]
		init
		{
			G = value;
		}
	}

	public CommentRow(string Key, long? Id, string Uid, string Name, string? Initial, string? Avatar, string When, string Text, double TextSize, double TextLine, double Opacity, Visibility FailedShown, string FailedText, string RetryText, string DiscardText, Visibility DeleteShown, string DeleteTip, string DeleteLabel, string Spoken)
	{
		this.m_A = Key;
		this.m_A = Id;
		this.a = Uid;
		this.B = Name;
		b = Initial;
		C = Avatar;
		c = When;
		D = Text;
		this.m_A = TextSize;
		this.a = TextLine;
		B = Opacity;
		this.m_A = FailedShown;
		d = FailedText;
		E = RetryText;
		e = DiscardText;
		a = DeleteShown;
		F = DeleteTip;
		f = DeleteLabel;
		G = Spoken;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahh());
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
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahI());
		P_0.Append((object?)Key);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahi());
		P_0.Append(Id.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ck());
		P_0.Append((object?)Uid);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
		P_0.Append((object?)Name);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahJ());
		P_0.Append((object?)Initial);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cj());
		P_0.Append((object?)Avatar);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahj());
		P_0.Append((object?)When);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EO());
		P_0.Append((object?)Text);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahK());
		P_0.Append(TextSize.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahk());
		P_0.Append(TextLine.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahL());
		P_0.Append(Opacity.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahl());
		P_0.Append(FailedShown.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahM());
		P_0.Append((object?)FailedText);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahm());
		P_0.Append((object?)RetryText);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahN());
		P_0.Append((object?)DiscardText);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahn());
		P_0.Append(DeleteShown.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DM());
		P_0.Append((object?)DeleteTip);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahO());
		P_0.Append((object?)DeleteLabel);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aho());
		P_0.Append((object?)Spoken);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CommentRow? left, CommentRow? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CommentRow? left, CommentRow? right)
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
		return ((((((((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Key)) * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(c)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(D)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<Visibility>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(d)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(E)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(e)) * -1521134295 + EqualityComparer<Visibility>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(F)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(f)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(G);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CommentRow);
	}

	[CompilerGenerated]
	public bool Equals(CommentRow? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Key, other.Key) && EqualityComparer<long?>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(this.B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<string>.Default.Equals(C, other.C) && EqualityComparer<string>.Default.Equals(c, other.c) && EqualityComparer<string>.Default.Equals(D, other.D) && EqualityComparer<double>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(this.a, other.a) && EqualityComparer<double>.Default.Equals(B, other.B) && EqualityComparer<Visibility>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(d, other.d) && EqualityComparer<string>.Default.Equals(E, other.E) && EqualityComparer<string>.Default.Equals(e, other.e) && EqualityComparer<Visibility>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(F, other.F) && EqualityComparer<string>.Default.Equals(f, other.f))
			{
				return EqualityComparer<string>.Default.Equals(G, other.G);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private CommentRow(CommentRow original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.a = original.a;
		this.B = original.B;
		b = original.b;
		C = original.C;
		c = original.c;
		D = original.D;
		this.m_A = original.m_A;
		this.a = original.a;
		B = original.B;
		this.m_A = original.m_A;
		d = original.d;
		E = original.E;
		e = original.e;
		a = original.a;
		F = original.F;
		f = original.f;
		G = original.G;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Key, out long? Id, out string Uid, out string Name, out string? Initial, out string? Avatar, out string When, out string Text, out double TextSize, out double TextLine, out double Opacity, out Visibility FailedShown, out string FailedText, out string RetryText, out string DiscardText, out Visibility DeleteShown, out string DeleteTip, out string DeleteLabel, out string Spoken)
	{
		Key = this.Key;
		Id = this.Id;
		Uid = this.Uid;
		Name = this.Name;
		Initial = this.Initial;
		Avatar = this.Avatar;
		When = this.When;
		Text = this.Text;
		TextSize = this.TextSize;
		TextLine = this.TextLine;
		Opacity = this.Opacity;
		FailedShown = this.FailedShown;
		FailedText = this.FailedText;
		RetryText = this.RetryText;
		DiscardText = this.DiscardText;
		DeleteShown = this.DeleteShown;
		DeleteTip = this.DeleteTip;
		DeleteLabel = this.DeleteLabel;
		Spoken = this.Spoken;
	}
}

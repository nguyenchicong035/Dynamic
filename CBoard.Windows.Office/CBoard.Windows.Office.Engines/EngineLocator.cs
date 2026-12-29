using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace CBoard.Windows.Office.Engines;

public class EngineLocator : IDisposable
{
	[CompilerGenerated]
	private static class A
	{
		public static Func<OfficeFamily, bool> A;

		public static Func<string?> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<IConversionEngine> A;

		public static Func<string, IConversionEngine> A;

		internal IConversionEngine A()
		{
			return new MsOfficeEngine();
		}

		internal IConversionEngine A(string P_0)
		{
			return new LibreOfficeEngine(P_0);
		}
	}

	private readonly object m_A = new object();

	private readonly Func<OfficeFamily, bool> m_A;

	private readonly Func<string?> m_A;

	private readonly Func<IConversionEngine> m_A;

	private readonly Func<string, IConversionEngine> m_A;

	private readonly Dictionary<OfficeFamily, IConversionEngine?> m_A = new Dictionary<OfficeFamily, IConversionEngine>();

	private IConversionEngine? m_A;

	private readonly Dictionary<string, IConversionEngine> m_A = new Dictionary<string, IConversionEngine>(StringComparer.OrdinalIgnoreCase);

	private string? m_A;

	private bool m_A;

	private bool m_a;

	public EngineLocator()
		: this(MsOfficeEngine.IsInstalled, LibreOfficeEngine.Find, () => new MsOfficeEngine(), (string P_0) => new LibreOfficeEngine(P_0))
	{
	}

	internal EngineLocator(Func<OfficeFamily, bool> officeProbe, Func<string?> libreOfficeProbe, Func<IConversionEngine> createOffice, Func<string, IConversionEngine> createLibreOffice)
	{
		this.m_A = officeProbe;
		this.m_A = libreOfficeProbe;
		this.m_A = createOffice;
		this.m_A = createLibreOffice;
	}

	public virtual IConversionEngine? Best(OfficeFamily family)
	{
		lock (this.m_A)
		{
			ObjectDisposedException.ThrowIf(this.m_a, this);
			if (this.m_A.TryGetValue(family, out IConversionEngine value))
			{
				return value;
			}
			IConversionEngine value2;
			if (this.m_A(family))
			{
				value2 = this.m_A ?? (this.m_A = this.m_A());
			}
			else
			{
				if (!this.m_A)
				{
					this.m_A = this.m_A();
					this.m_A = true;
				}
				value2 = null;
				string text = this.m_A;
				if (text != null && !this.m_A.TryGetValue(text, out value2))
				{
					this.m_A.Add(text, value2 = this.m_A(text));
				}
			}
			this.m_A.Add(family, value2);
			return value2;
		}
	}

	public void Refresh()
	{
		lock (this.m_A)
		{
			ObjectDisposedException.ThrowIf(this.m_a, this);
			this.m_A.Clear();
			this.m_A = false;
		}
	}

	public void Dispose()
	{
		IConversionEngine conversionEngine;
		IConversionEngine[] array;
		lock (this.m_A)
		{
			if (this.m_a)
			{
				return;
			}
			this.m_a = true;
			conversionEngine = this.m_A;
			array = this.m_A.Values.ToArray();
		}
		try
		{
			conversionEngine?.Dispose();
		}
		finally
		{
			IConversionEngine[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].Dispose();
			}
		}
	}
}

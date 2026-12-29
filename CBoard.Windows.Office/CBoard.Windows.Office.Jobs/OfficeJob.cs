using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace CBoard.Windows.Office.Jobs;

public sealed class OfficeJob
{
	[CompilerGenerated]
	private readonly Guid m_A;

	[CompilerGenerated]
	private readonly Guid a;

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> m_A;

	[CompilerGenerated]
	private readonly object? m_A;

	[CompilerGenerated]
	private string? B;

	[CompilerGenerated]
	private JobStatus m_A;

	[CompilerGenerated]
	private double m_A;

	[CompilerGenerated]
	private IReadOnlyList<string> a = Array.Empty<string>();

	[CompilerGenerated]
	private long m_A;

	[CompilerGenerated]
	private object? a;

	[CompilerGenerated]
	private OfficeErrorKind? m_A;

	[CompilerGenerated]
	private bool m_A;

	[CompilerGenerated]
	private string? b;

	[CompilerGenerated]
	private readonly DateTimeOffset m_A = DateTimeOffset.UtcNow;

	[CompilerGenerated]
	private DateTimeOffset? m_A;

	public Guid Id
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
	}

	public Guid BatchId
	{
		[CompilerGenerated]
		get
		{
			return this.a;
		}
	}

	public string ToolId
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return this.a;
		}
	}

	public IReadOnlyList<string> Inputs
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
			return this.m_A;
		}
	}

	public string? OutputFolder
	{
		[CompilerGenerated]
		get
		{
			return B;
		}
		[CompilerGenerated]
		internal set
		{
			B = text;
		}
	}

	public JobStatus Status
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		internal set
		{
			this.m_A = jobStatus;
		}
	}

	public double Progress
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		internal set
		{
			this.m_A = num;
		}
	}

	public IReadOnlyList<string> Outputs
	{
		[CompilerGenerated]
		get
		{
			return this.a;
		}
		[CompilerGenerated]
		internal set
		{
			this.a = readOnlyList;
		}
	}

	public long OutputBytes
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		internal set
		{
			this.m_A = num;
		}
	}

	public object? Result
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
		[CompilerGenerated]
		internal set
		{
			a = obj;
		}
	}

	public OfficeErrorKind? Error
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		internal set
		{
			this.m_A = officeErrorKind;
		}
	}

	public bool EncryptedPdfTooLarge
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		internal set
		{
			this.m_A = flag;
		}
	}

	public string? ErrorFile
	{
		[CompilerGenerated]
		get
		{
			return b;
		}
		[CompilerGenerated]
		internal set
		{
			b = text;
		}
	}

	public DateTimeOffset CreatedAt
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
	}

	public DateTimeOffset? FinishedAt
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		internal set
		{
			this.m_A = dateTimeOffset;
		}
	}

	internal OfficeJob(Guid batchId, string toolId, IReadOnlyList<string> inputs, string? outputFolder, object? options = null)
	{
		this.m_A = Guid.NewGuid();
		this.a = batchId;
		this.m_A = toolId;
		this.m_A = Array.AsReadOnly(inputs.ToArray());
		this.a = Path.GetFileName(inputs[0]);
		OutputFolder = outputFolder;
		this.m_A = options;
	}

	internal OfficeJob A()
	{
		return (OfficeJob)MemberwiseClone();
	}
}

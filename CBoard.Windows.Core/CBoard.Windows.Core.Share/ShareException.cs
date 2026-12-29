using System;
using System.Net;
using System.Runtime.CompilerServices;

namespace CBoard.Windows.Core.Share;

public sealed class ShareException : Exception
{
	[CompilerGenerated]
	private readonly HttpStatusCode? A;

	public HttpStatusCode? StatusCode
	{
		[CompilerGenerated]
		get
		{
			return A;
		}
	}

	public ShareException(string message, HttpStatusCode? statusCode = null, Exception? innerException = null)
	{
		A = statusCode;
		base._002Ector(message, innerException);
	}
}

using System;
using System.Net;
using System.Runtime.CompilerServices;

namespace CBoard.Windows.Core.Share;

public sealed class FriendsException(string error, string? who = null, HttpStatusCode? statusCode = null) : Exception(error)
{
	[CompilerGenerated]
	private readonly string A = error;

	[CompilerGenerated]
	private readonly string? a = who;

	[CompilerGenerated]
	private readonly HttpStatusCode? A = statusCode;

	public string Error
	{
		[CompilerGenerated]
		get
		{
			return this.error;
		}
	}

	public string? Who
	{
		[CompilerGenerated]
		get
		{
			return who;
		}
	}

	public HttpStatusCode? StatusCode
	{
		[CompilerGenerated]
		get
		{
			return statusCode;
		}
	}
}

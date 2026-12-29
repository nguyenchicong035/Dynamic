using System;
using System.IO;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Storage;

public static class MarkOfTheWeb
{
	public static void Apply(string path, Uri? source = null)
	{
		string contents = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.at() + (((object)source == null) ? string.Empty : (_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aU() + source.AbsoluteUri + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.au()));
		try
		{
			File.WriteAllText(path + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aV(), contents);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is NotSupportedException) ? 1 : 0) != 0)
		{
		}
	}
}

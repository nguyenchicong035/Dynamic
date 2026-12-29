using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Lan;
using CBoard.Windows.Core.Storage;
using a;

namespace CBoard.Windows.Core.Share;

public static class FriendFileReceiver
{
	public static LanFileOffer Offer(ShareClient share, FriendFileOffer file, string senderName, string? senderAvatar, Func<string, string> reserve, ICompanionLog log)
	{
		LanFileOffer lanFileOffer = new LanFileOffer(senderName, new I<LanFile>(new LanFile(file.Name, file.Size)))
		{
			FromFriend = true,
			ExpiresAt = file.ExpiresAt,
			SenderAvatar = senderAvatar,
			SenderId = file.From
		};
		A(share, file, lanFileOffer, reserve, log);
		return lanFileOffer;
	}

	public static async Task<LanFileOffer?> OfferTextAsync(ShareClient share, FriendFileOffer file, string senderName, string? senderAvatar, ICompanionLog log)
	{
		_ = 1;
		try
		{
			SharedFile sharedFile = await share.FindFileAsync(file.Code, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			if ((object)sharedFile == null || !sharedFile.IsText)
			{
				return null;
			}
			string text = await share.ReadTextAsync(sharedFile.Url, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			LanFileOffer obj = new LanFileOffer(senderName, Array.Empty<LanFile>())
			{
				FromFriend = true,
				ExpiresAt = file.ExpiresAt,
				SenderAvatar = senderAvatar,
				SenderId = file.From,
				Text = text
			};
			obj.A();
			return obj;
		}
		catch (ShareException exception)
		{
			log.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ks(), exception);
			return null;
		}
	}

	private static async Task A(ShareClient P_0, FriendFileOffer P_1, LanFileOffer P_2, Func<string, string> P_3, ICompanionLog P_4)
	{
		IReadOnlyList<string> saved = null;
		try
		{
			TimeSpan timeSpan = P_1.ExpiresAt - DateTimeOffset.UtcNow;
			if (!(await P_2.A((timeSpan > TimeSpan.Zero) ? timeSpan : TimeSpan.Zero, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false)))
			{
				return;
			}
			SharedFile sharedFile = await P_0.FindFileAsync(P_1.Code, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			if ((object)sharedFile == null || sharedFile.Name != P_1.Name)
			{
				throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KT());
			}
			string text = (P_2.Reserve ?? P_3)(sharedFile.Name);
			string text2 = text + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kt();
			try
			{
				await using (FileStream destination = new FileStream(text2, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
				{
					await P_0.DownloadAsync(sharedFile.Url, destination, CancellationToken.None, P_2.A).ConfigureAwait(continueOnCapturedContext: false);
				}
				if (File.Exists(text))
				{
					text = (P_2.Reserve ?? P_3)(sharedFile.Name);
				}
				File.Move(text2, text);
				MarkOfTheWeb.Apply(text, sharedFile.Url);
				saved = new I<string>(text);
				P_4.Info(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KU());
			}
			catch
			{
				try
				{
					File.Delete(text2);
				}
				catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
				{
				}
				throw;
			}
		}
		catch (Exception ex2) when (((ex2 is ShareException || ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			P_4.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ku(), ex2);
		}
		finally
		{
			P_2.A(saved);
		}
	}
}

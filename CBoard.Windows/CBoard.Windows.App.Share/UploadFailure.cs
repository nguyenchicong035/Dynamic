namespace CBoard.Windows.App.Share;

internal enum UploadFailure
{
	None,
	TooLarge,
	TooMany,
	Unreadable,
	RateLimited,
	DailyLimit,
	PremiumOnly,
	Failed
}

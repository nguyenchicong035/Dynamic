using System;

namespace CBoard.Windows.Core.Lan;

public interface IPairingCode
{
	DateTimeOffset ExpiresAt { get; }

	string ToJson();
}

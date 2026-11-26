using System;
using BlockBlast.UI;

// One SDK display owns one ticket. Closing alone can never manufacture a reward.
public sealed class RewardedRequest
{
    private Action<RewardResult> callback;
    private bool earned, finished;
    private Action displayClosed;
    private bool closed;

    public bool HasEarned => earned;

    public RewardedRequest(Action<RewardResult> completed)
    {
        callback = completed;
    }

    public RewardedRequest(Action<RewardResult> completed, Action onDisplayClosed)
    {
        callback = completed;
        displayClosed = onDisplayClosed;
    }

    public void Earn()
    {
        if (!finished)
        {
            earned = true;
        }
    }

    public void CancelRecipient()
    {
        callback = null;
        displayClosed = null;
        finished = true;
    }

    public void NotifyDisplayClosed()
    {
        if (closed || finished)
        {
            return;
        }

        closed = true;
        var recipient = displayClosed;
        displayClosed = null;
        recipient?.Invoke();
    }

    public void Close() => Finish(earned ? RewardResult.Earned : RewardResult.Cancelled);

    public void Fail() => Finish(RewardResult.Failed);

    private void Finish(RewardResult result)
    {
        if (finished)
        {
            return;
        }

        finished = true;
        var recipient = callback;
        callback = null;
        recipient?.Invoke(result);
    }
}

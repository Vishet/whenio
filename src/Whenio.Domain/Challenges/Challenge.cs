using FluentResults;
using SharedKernel;

namespace Whenio.Domain.Challenges;

public sealed class Challenge : Entity
{
    public string Title { get; private set; }
    public bool Daily { get; private set; }
    public Guid FrameId { get; private set; }
    public int FrameSecond { get; private set; }
    public int DurationSeconds { get; private set; }

    private Challenge(
        Guid id,
        string title,
        bool daily,
        Guid frameId,
        int frameSecond,
        int durationSeconds) : base(id)
    {
        Title = title;
        Daily = daily;
        FrameId = frameId;
        FrameSecond = frameSecond;
        DurationSeconds = durationSeconds;
    }

    public static Result<Challenge> Create(
        string title,
        bool daily,
        Guid frameId,
        int frameSecond,
        int durationSeconds)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return ChallengeError.InvalidTitle;
        }

        if (durationSeconds <= 0)
        {
            return ChallengeError.InvalidDurationSeconds;
        }

        if (frameSecond < 0 || frameSecond > durationSeconds)
        {
            return ChallengeError.InvalidFrameSecond;
        }

        return new Challenge(
            Guid.CreateVersion7(),
            title,
            daily,
            frameId,
            frameSecond,
            durationSeconds);
    }
}
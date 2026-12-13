using FluentResults;
using SharedKernel;

namespace Whenio.Domain.Challenges;

public sealed class Challenge : Entity
{
    public string Title { get; private set; }
    public bool Daily { get; private set; }
    public string FrameUrl { get; private set; }
    public int FrameSecond { get; private set; }
    
    private Challenge(
        Guid id, string title, bool daily, string frameUrl, int frameSecond) : base(id)
    {
        Title = title;
        Daily = daily;
        FrameUrl = frameUrl;
        FrameSecond = frameSecond;
    }
    
    public static Result<Challenge> Create(string title, bool daily, string frameUrl, int frameSecond)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return ChallengeError.InvalidTitle;
        }

        if (frameSecond < 0)
        {
            return ChallengeError.InvalidFrameSecond;
        }

        return new Challenge(Guid.CreateVersion7(), title, daily, frameUrl, frameSecond);
    }
}
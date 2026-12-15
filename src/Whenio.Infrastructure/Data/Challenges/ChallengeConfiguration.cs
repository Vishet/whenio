using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Whenio.Domain.Challenges;

namespace Whenio.Infrastructure.Data.Challenges;

internal sealed class ChallengeConfiguration : IEntityTypeConfiguration<Challenge>
{
    public void Configure(EntityTypeBuilder<Challenge> builder)  
    {
        builder.HasKey(c => c.Id);
        
        builder.Property(c => c.Id)
            .ValueGeneratedNever();

        builder.HasData(new
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Title = "Daily Challenge",
            Daily = true,
            FrameUrl = "https://example.com/daily-challenge-frame",
            FrameSecond = 10
        });
    }
}
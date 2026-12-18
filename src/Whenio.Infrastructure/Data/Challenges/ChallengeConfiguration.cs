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
/*
        builder.HasData(new
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Title = "Daily Challenge",
            Daily = true,
            FrameId = Guid.Parse("019470a4-7b2c-7d8e-9f1a-2b3c4d5e6f7a"),
            FrameSecond = 10
        });
        */
    }
}
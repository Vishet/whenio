using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Whenio.Domain.Challenges;
using Whenio.Domain.Matches;

namespace Whenio.Infrastructure.Data.Matches;

internal sealed class MatchConfiguration : IEntityTypeConfiguration<Match>
{
    public void Configure(EntityTypeBuilder<Match> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .ValueGeneratedNever();

        builder.HasOne<Challenge>()
            .WithMany()
            .HasForeignKey(m => m.ChallengeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => new { m.PlayerId, m.ChallengeId })
            .IsUnique();
    }
}
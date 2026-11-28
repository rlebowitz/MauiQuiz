using Hebrew.Quiz.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hebrew.Quiz.Data.Configurations
{
    public class MatchPairConfiguration : IEntityTypeConfiguration<MatchPairEntity>
    {
        public void Configure(EntityTypeBuilder<MatchPairEntity> builder)
        {
            builder.ToTable("MatchPairs");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.EnLeft).HasMaxLength(200).IsRequired();
            builder.Property(p => p.HeLeft).HasMaxLength(200).IsRequired();
            builder.Property(p => p.EnRight).HasMaxLength(200).IsRequired();
            builder.Property(p => p.HeRight).HasMaxLength(200).IsRequired();

            builder.HasOne(p => p.Exercise)
                .WithMany(e => e.MatchPairs)
                .HasForeignKey(p => p.ExerciseId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

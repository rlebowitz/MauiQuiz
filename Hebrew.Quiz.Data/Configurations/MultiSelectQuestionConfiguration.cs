using Hebrew.Quiz.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hebrew.Quiz.Data.Configurations
{
    public class MultiSelectQuestionConfiguration : IEntityTypeConfiguration<MultiSelectQuestionEntity>
    {
        public void Configure(EntityTypeBuilder<MultiSelectQuestionEntity> builder)
        {
            builder.ToTable("MultiSelectQuestions");
            builder.HasKey(q => q.Id);
            builder.Property(q => q.EnPrompt).HasMaxLength(500).IsRequired();
            builder.Property(q => q.HePrompt).HasMaxLength(500).IsRequired();

            builder.HasOne(q => q.Exercise)
                .WithMany(e => e.MultiSelectQuestions)
                .HasForeignKey(q => q.ExerciseId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(q => q.Options)
                .WithOne(o => o.Question)
                .HasForeignKey(o => o.MultiSelectQuestionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

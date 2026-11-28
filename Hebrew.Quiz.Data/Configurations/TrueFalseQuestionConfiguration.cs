using Hebrew.Quiz.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hebrew.Quiz.Data.Configurations
{
    public class TrueFalseQuestionConfiguration : IEntityTypeConfiguration<TrueFalseQuestionEntity>
    {
        public void Configure(EntityTypeBuilder<TrueFalseQuestionEntity> builder)
        {
            builder.ToTable("TrueFalseQuestions");
            builder.HasKey(q => q.Id);
            builder.Property(q => q.EnStatement).HasMaxLength(500).IsRequired();
            builder.Property(q => q.HeStatement).HasMaxLength(500).IsRequired();

            builder.HasOne(q => q.Exercise)
                .WithMany(e => e.TrueFalseQuestions)
                .HasForeignKey(q => q.ExerciseId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

using Hebrew.Quiz.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hebrew.Quiz.Data.Configurations
{
    public class FillInQuestionConfiguration : IEntityTypeConfiguration<FillInQuestionEntity>
    {
        public void Configure(EntityTypeBuilder<FillInQuestionEntity> builder)
        {
            builder.ToTable("FillInQuestions");
            builder.HasKey(q => q.Id);
            builder.Property(q => q.EnPrompt).HasMaxLength(500).IsRequired();
            builder.Property(q => q.HePrompt).HasMaxLength(500).IsRequired();
            builder.PrimitiveCollection(q => q.AcceptedEn);
            builder.PrimitiveCollection(q => q.AcceptedHe);

            builder.HasOne(q => q.Exercise)
                .WithMany(e => e.FillInQuestions)
                .HasForeignKey(q => q.ExerciseId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

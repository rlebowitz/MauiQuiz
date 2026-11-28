using Hebrew.Quiz.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hebrew.Quiz.Data.Configurations
{
    public class ExerciseConfiguration : IEntityTypeConfiguration<ExerciseEntity>
    {
        public void Configure(EntityTypeBuilder<ExerciseEntity> builder)
        {
            builder.ToTable("Exercises");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.EnTitle).HasMaxLength(200).IsRequired();
            builder.Property(e => e.HeTitle).HasMaxLength(200).IsRequired();
            builder.Property(e => e.QuizType)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            builder.HasMany(e => e.Categories)
                .WithMany(c => c.Exercises)
                .UsingEntity(j => j.ToTable("ExerciseCategories"));
        }
    }
}

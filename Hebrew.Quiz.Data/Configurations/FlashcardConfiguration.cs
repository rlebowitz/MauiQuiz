using Hebrew.Quiz.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hebrew.Quiz.Data.Configurations
{
    public class FlashcardConfiguration : IEntityTypeConfiguration<FlashcardEntity>
    {
        public void Configure(EntityTypeBuilder<FlashcardEntity> builder)
        {
            builder.ToTable("Flashcards");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.EnFront).HasMaxLength(300).IsRequired();
            builder.Property(c => c.HeFront).HasMaxLength(300).IsRequired();
            builder.Property(c => c.EnBack).HasMaxLength(500).IsRequired();
            builder.Property(c => c.HeBack).HasMaxLength(500).IsRequired();

            builder.HasOne(c => c.Exercise)
                .WithMany(e => e.Flashcards)
                .HasForeignKey(c => c.ExerciseId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

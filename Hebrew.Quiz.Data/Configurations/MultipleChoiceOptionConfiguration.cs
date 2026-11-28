using Hebrew.Quiz.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hebrew.Quiz.Data.Configurations
{
    public class MultipleChoiceOptionConfiguration : IEntityTypeConfiguration<MultipleChoiceOptionEntity>
    {
        public void Configure(EntityTypeBuilder<MultipleChoiceOptionEntity> builder)
        {
            builder.ToTable("MultipleChoiceOptions");
            builder.HasKey(o => o.Id);
            builder.Property(o => o.EnText).HasMaxLength(300).IsRequired();
            builder.Property(o => o.HeText).HasMaxLength(300).IsRequired();
            builder.HasIndex(o => new { o.MultipleChoiceQuestionId, o.OptionIndex }).IsUnique();
        }
    }
}

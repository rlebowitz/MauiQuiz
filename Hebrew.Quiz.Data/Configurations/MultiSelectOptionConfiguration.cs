using Hebrew.Quiz.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hebrew.Quiz.Data.Configurations
{
    public class MultiSelectOptionConfiguration : IEntityTypeConfiguration<MultiSelectOptionEntity>
    {
        public void Configure(EntityTypeBuilder<MultiSelectOptionEntity> builder)
        {
            builder.ToTable("MultiSelectOptions");
            builder.HasKey(o => o.Id);
            builder.Property(o => o.EnText).HasMaxLength(300).IsRequired();
            builder.Property(o => o.HeText).HasMaxLength(300).IsRequired();
            builder.HasIndex(o => new { o.MultiSelectQuestionId, o.OptionIndex }).IsUnique();
        }
    }
}

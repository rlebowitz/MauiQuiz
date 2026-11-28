using Hebrew.Quiz.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hebrew.Quiz.Data.Configurations
{
    public class OrderingItemConfiguration : IEntityTypeConfiguration<OrderingItemEntity>
    {
        public void Configure(EntityTypeBuilder<OrderingItemEntity> builder)
        {
            builder.ToTable("OrderingItems");
            builder.HasKey(i => i.Id);
            builder.Property(i => i.EnText).HasMaxLength(300).IsRequired();
            builder.Property(i => i.HeText).HasMaxLength(300).IsRequired();

            builder.HasOne(i => i.Exercise)
                .WithMany(e => e.OrderingItems)
                .HasForeignKey(i => i.ExerciseId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

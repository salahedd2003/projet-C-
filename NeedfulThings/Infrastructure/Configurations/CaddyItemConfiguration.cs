using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeedfulThings.Domain.Entities;

namespace NeedfulThings.Infrastructure.Configurations
{
    public class CaddyItemConfiguration : IEntityTypeConfiguration<CaddyItem>
    {
        public void Configure(EntityTypeBuilder<CaddyItem> builder)
        {
            builder.ToTable("caddy_items");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(x => x.Quantity).HasColumnName("quantity").IsRequired();
            builder.Property(x => x.CaddyId).HasColumnName("caddyId").IsRequired();
            builder.Property(x => x.BookId).HasColumnName("bookId").IsRequired();
            builder.HasIndex(x => new { x.CaddyId, x.BookId }).IsUnique();

            builder.HasOne(x => x.Book).WithMany(x => x.CaddyItems).HasForeignKey(x => x.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Caddy).WithMany(x => x.Items).HasForeignKey(x => x.CaddyId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

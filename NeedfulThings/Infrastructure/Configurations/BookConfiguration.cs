using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeedfulThings.Domain.Entities;

namespace NeedfulThings.Infrastructure.Configurations
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("books");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(x => x.Title).HasColumnName("title").IsRequired().HasMaxLength(200);
            builder.Property(x => x.StockQuantity).HasColumnName("stock_quantity").IsRequired();
            builder.Property(x => x.Price).HasColumnName("price").IsRequired().HasPrecision(10,2);
            builder.Property(x => x.PublishYear).HasColumnName("publish_year").IsRequired();
            builder.Property(x => x.Isbn).HasColumnName("isbn").IsRequired().HasMaxLength(13);
            builder.HasIndex(x => x.Isbn).IsUnique();
            builder.Property(x => x.PageCount).HasColumnName("page_count").IsRequired();
            builder.Property(x => x.AuthorId).HasColumnName("author_id").IsRequired();
            builder.Property(x => x.SubjectId).HasColumnName("subject_id").IsRequired();
            builder.HasOne(x => x.Author).WithMany(x => x.Books).HasForeignKey(x => x.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Subject).WithMany(x => x.Books).HasForeignKey(x => x.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

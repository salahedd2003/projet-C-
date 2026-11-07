using NeedfulThings.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NeedfulThings.Infrastructure.Configurations;

public class SellerItemConfiguration : IEntityTypeConfiguration<SellerItem>
{
    public void Configure(EntityTypeBuilder<SellerItem> builder)
    {
        builder.ToTable("seller_items");
        builder.HasKey(x => new { x.SellerId, x.BookId });
        builder.Property(x => x.SellerId).HasColumnName("sellerId").IsRequired();
        builder.Property(x => x.BookId).HasColumnName("bookId").IsRequired();
        builder.Property(x => x.QuantityInStock).HasColumnName("quantity_in_stock").IsRequired();
        builder.Property(x => x.Price).HasColumnName("price").HasPrecision(10, 2).IsRequired();

        builder.HasOne(x => x.Seller).WithMany(x => x.SellerItems).HasForeignKey(x => x.SellerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Book).WithMany(x => x.SellerItems).HasForeignKey(x => x.BookId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
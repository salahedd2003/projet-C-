using NeedfulThings.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NeedfulThings.Infrastructure.Configurations;

public class SellerItemConfiguration : IEntityTypeConfiguration<SellerItem>
{
    public void Configure(EntityTypeBuilder<SellerItem> builder)
    {
        builder.HasKey(si => new { si.SellerId, si.BookId });
    }
}
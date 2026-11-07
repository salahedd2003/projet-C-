using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeedfulThings.Domain.Entities;

namespace NeedfulThings.Infrastructure.Configurations
{
    public class CaddyConfiguration : IEntityTypeConfiguration<Caddy>
    {
        public void Configure(EntityTypeBuilder<Caddy> builder)
        {

            builder.ToTable("caddies");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id");
            builder.Property(x => x.Date).HasColumnName("date").IsRequired();
            builder.Property(x => x.Amount).HasColumnName("amount").HasPrecision(10, 2).IsRequired();
            builder.Property(x => x.Payed).HasColumnName("payed").HasDefaultValue(false).IsRequired();
            builder.Property(x => x.ClientId).HasColumnName("clientId").IsRequired();
            builder.HasIndex(x => new { x.ClientId, x.Date });

            builder.HasOne(x => x.Client).WithMany(x => x.Caddies).HasForeignKey(x => x.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
            


        }
    }
}
